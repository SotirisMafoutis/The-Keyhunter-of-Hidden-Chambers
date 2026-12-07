using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // ◊ÒÂÈ‹ÊÂÙ·È „È· ÙÔ Restart

public class PlayerHealth : MonoBehaviour
{
    private float health;
    private float shield;
    private float lerpTimer;
    private float shieldLerpTimer;

    public float maxHealth = 100f;
    public float maxShield = 100f;
    public float chipSpeed = 2f;

    public Image frontHealthBar;
    public Image backHealthBar;

    [SerializeField] private GameOverManager gameOverManager;
    private bool isDead = false;

    [Header("Shield UI")]
    public Image frontShieldBar;

   
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // ¡’‘« « ”’Õ¡—‘«”« ‘—≈◊≈… œ–Ÿ”ƒ«–œ‘≈ ”≈  ¡»≈ RESTART
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        health = maxHealth;
        shield = 0f;
        isDead = false;

        PlayerMotor motor = GetComponent<PlayerMotor>();
        PlayerLook look = GetComponent<PlayerLook>();
        PlayerShooting shooting = GetComponent<PlayerShooting>();
        PlayerInteract interact = GetComponent<PlayerInteract>(); 

        if (motor != null) motor.enabled = true;
        if (look != null) look.enabled = true;
        if (shooting != null) shooting.enabled = true;
        if (interact != null) interact.enabled = true; 

        FindUIReferences();

        if (frontShieldBar != null)
            frontShieldBar.fillAmount = 0f;
    }

    void Update()
    {
        health = Mathf.Clamp(health, 0, maxHealth);
        shield = Mathf.Clamp(shield, 0, maxShield);

        UpdateHealthUI();
        UpdateShieldUI();
    }

    private void FindUIReferences()
    {
       
        frontHealthBar = GameObject.Find("FrontHealthBar")?.GetComponent<Image>();
        backHealthBar = GameObject.Find("BackHealthBar")?.GetComponent<Image>();
        frontShieldBar = GameObject.Find("Shieldbar")?.GetComponent<Image>();
        gameOverManager = FindObjectOfType<GameOverManager>();
    }

    public void UpdateHealthUI()
    {
        if (frontHealthBar == null || backHealthBar == null) return;

        float fillF = frontHealthBar.fillAmount;
        float fillB = backHealthBar.fillAmount;
        float hFraction = health / maxHealth;

        if (fillB > hFraction)
        {
            frontHealthBar.fillAmount = hFraction;
            backHealthBar.color = Color.red;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            percentComplete = percentComplete * percentComplete;
            backHealthBar.fillAmount = Mathf.Lerp(fillB, hFraction, percentComplete);
        }
        if (fillF < hFraction)
        {
            backHealthBar.color = Color.green;
            backHealthBar.fillAmount = hFraction;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            percentComplete = percentComplete * percentComplete;
            frontHealthBar.fillAmount = Mathf.Lerp(fillF, backHealthBar.fillAmount, percentComplete);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        if (shield > 0)
        {
            float healthDamage = damage * 0.5f;
            float shieldDamage = damage * 2f;
            health -= healthDamage;
            shield -= shieldDamage;
            if (shield < 0f) shield = 0f;
        }
        else
        {
            health -= damage;
        }
        lerpTimer = 0f;
        shieldLerpTimer = 0f;

        if (frontShieldBar != null)
        {
            frontShieldBar.fillAmount = shield / maxShield;
        }

        if (health <= 0 && !isDead)
        {
            isDead = true;
            if (gameOverManager != null)
            {
                gameOverManager.ShowGameOver();
            }
        }
    }

    public void RestoreHealth(float healAmount)
    {
        Debug.Log($"RestoreHealth called! health before: {health} healAmount: {healAmount}");
        health += healAmount;
        lerpTimer = 0f;
        Debug.Log($"health after: {health}");
    }

    public void AddShield(float amount)
    {
        shield += amount;
        if (shield > maxShield) shield = maxShield;

        if (frontShieldBar != null)
        {
            frontShieldBar.fillAmount = shield / maxShield;
        }
    }

    public void UpdateShieldUI()
    {
        if (frontShieldBar == null) return;
        float sFraction = shield / maxShield;
        frontShieldBar.fillAmount = Mathf.Lerp(frontShieldBar.fillAmount, sFraction, Time.deltaTime * chipSpeed);
    }
    

}