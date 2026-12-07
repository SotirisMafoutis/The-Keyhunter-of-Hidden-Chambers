using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public StateMachine stateMachine;
    public NavMeshAgent agent;
    public GameObject player;
    public NavMeshAgent Agent { get => agent; }
    public GameObject Player { get => player; }

    private Vector3 lastValidPosition;

    [Header("Sight Values")]
    public Path path;
    public float sightDistance = 20f;
    public float fieldOfView = 85f;
    public float eyeHeight;

    [Header("Weapon Values")]
    public Transform gunBarrel;
    [Range(0.1f, 10f)]
    public float fireRate;
    public int bulletDamage = 10;

    [Header("Animation")]
    private Animator animator;
    [SerializeField] private string currentState;

    public bool wasAwareOfPlayer = false;
    private bool isAggro = false;

    [Header("Secret Room")]
    public bool isSecretRoomEnemy = false;

    public Transform eyeTransform;

    void Start()
    {
        stateMachine = GetComponent<StateMachine>();
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player");
        animator = GetComponentInChildren<Animator>();
        StartCoroutine(InitializeEnemy());
    }

    void Update()
    {
        if (stateMachine == null || stateMachine.activeState == null) return;
        if (agent == null || !agent.isOnNavMesh) return;

        UpdateAnimations();
        CanSeePlayer();
        currentState = stateMachine.activeState.ToString();

        bool isAware = stateMachine.activeState is AttackState;
        if (isAware && !wasAwareOfPlayer)
        {
            if (MusicManager.Instance != null)
                MusicManager.Instance.EnemySpottedPlayer();
        }
        else if (!isAware && wasAwareOfPlayer)
        {
            if (MusicManager.Instance != null)
                MusicManager.Instance.EnemyLostPlayer();
        }
        wasAwareOfPlayer = isAware;

        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
    }

    private IEnumerator InitializeEnemy()
    {
        yield return null;
        yield return null; // 2 frames καθυστερηση

        agent = GetComponent<NavMeshAgent>();
        if (agent.isOnNavMesh)
        {
            stateMachine.Initialise();
        }
        else
        {
            Debug.LogWarning($"{gameObject.name} is not on NavMesh!");
        }
    }

    public void OnHit()
    {
        isAggro = true;
        sightDistance = 1000f;
    }

    public bool CanSeePlayer()
    {
        if (isAggro) return true;
        if (player != null)
        {
            if (Vector3.Distance(transform.position, player.transform.position) < sightDistance)
            {
                Vector3 targetDirection = player.transform.position - eyeTransform.position;
                float angleToPlayer = Vector3.Angle(eyeTransform.forward, targetDirection);
                if (angleToPlayer <= fieldOfView)
                {
                    Ray ray = new Ray(eyeTransform.position, targetDirection.normalized);
                    RaycastHit hitInfo;
                    Debug.DrawRay(ray.origin, ray.direction * sightDistance, Color.red);
                    if (Physics.Raycast(ray, out hitInfo, sightDistance))
                    {
                        if (hitInfo.transform.IsChildOf(player.transform) ||
                            hitInfo.transform.gameObject == player)
                        {
                            Debug.DrawRay(ray.origin, ray.direction * sightDistance, Color.green);
                            return true;
                        }
                    }
                }
            }
        }
        return false;
    }

    private void UpdateAnimations()
    {
        if (animator == null) return;
        float speed = agent.velocity.magnitude;
        animator.SetFloat("Speed", speed);
    }
}