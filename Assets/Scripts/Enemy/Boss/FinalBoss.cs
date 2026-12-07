using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FinalBoss : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 1000f;
    public float currentHealth;
    public int attackDamage = 30;

    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float attackRange = 2f;
    public float detectionRange = 20f;

    [Header("Attack Timing")]
    public float attackCooldown = 2f;
    public float enragedAttackCooldown = 1f;
    private float nextAttackTime = 0f;

    [Header("References")]
    public WinScreen winScreen;

    private NavMeshAgent agent;
    private Animator animator;
    private GameObject player;
    private PlayerHealth playerHealth;

    private bool isDead = false;
    private bool isEnraged = false;
    private bool isAttacking = false;
    private bool hasStartedBossFight = false;
    void Awake()
    {
        currentHealth = maxHealth;

        NavMeshAgent ag = GetComponent<NavMeshAgent>();
        if (ag != null) ag.enabled = false;

        if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, 10f))
        {
            transform.position = hit.point;
        }

        if (ag != null) ag.enabled = true;
    }

    void Start()
    {
       
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();

        agent.speed = walkSpeed;
    }

    void Update()
    {
        if (isDead || player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
        
        if (!isEnraged && currentHealth <= maxHealth * 0.5f)
        {
            EnterEnragedMode();
        }
        if (distanceToPlayer <= detectionRange && !hasStartedBossFight)
        {
            hasStartedBossFight = true;
            if (MusicManager.Instance != null)
                MusicManager.Instance.StartBossFight();
        }
        if (distanceToPlayer <= detectionRange)
        {
            transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));

            if (distanceToPlayer <= attackRange)
            {
                agent.SetDestination(transform.position);
                animator.SetBool("IsRunning", false);

                if (Time.time >= nextAttackTime && !isAttacking)
                {
                    StartCoroutine(PerformAttack());
                }
            }
            else
            {
                agent.SetDestination(player.transform.position);
                animator.SetBool("IsRunning", true);
            }
        }
        else
        {
            agent.SetDestination(transform.position);
            animator.SetBool("IsRunning", false);
        }
    }

    private IEnumerator PerformAttack()
    {
        isAttacking = true;

        int attackType = isEnraged ? Random.Range(0, 3) : Random.Range(0, 2);

        if (attackType == 0)
            animator.SetTrigger("Attack");
        else if (attackType == 1)
            animator.SetTrigger("Attack_2");
        else
            animator.SetTrigger("Attack_3");

        yield return new WaitForSeconds(0.5f);

        if (player != null)
        {
            float dist = Vector3.Distance(transform.position, player.transform.position);
            if (dist <= attackRange + 0.5f && playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
                Debug.Log($"Boss attacked! Damage: {attackDamage}");
            }
        }

        float cooldown = isEnraged ? enragedAttackCooldown : attackCooldown;
        nextAttackTime = Time.time + cooldown;

        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
    }

    private void EnterEnragedMode()
    {
        isEnraged = true;
        agent.speed = runSpeed;
        animator.SetBool("Enraged", true);
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayBossEnragedRoar();
    }
    public void TakeDamage(float damage)
    {
       
        Debug.Log($"[FinalBoss] TakeDamage called! Damage incoming: {damage}. Current HP before hit: {currentHealth}");

        if (isDead)
        {
            Debug.LogWarning("[FinalBoss] Damage blocked because isDead is TRUE!");
            return;
        }

        currentHealth -= damage;

        if (animator != null)
        {
            animator.SetTrigger("GetHit");
        }

        
        Debug.Log($"[FinalBoss] Damage applied! New HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        agent.SetDestination(transform.position);
        agent.speed = 0;
        animator.SetTrigger("Death");
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayBossDeathSound();
            MusicManager.Instance.StopBossFight();
        }
        StartCoroutine(ShowWinScreen());
    }

    private IEnumerator ShowWinScreen()
    {
        yield return new WaitForSeconds(3f);
        if (winScreen != null)
            winScreen.ShowWinScreen();
    }
}