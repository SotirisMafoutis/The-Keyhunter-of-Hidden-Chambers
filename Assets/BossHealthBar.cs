using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private GameObject healthBarUI;
    [SerializeField] private FinalBoss boss;
    [SerializeField] private float displayRange = 30f;
    [SerializeField] private Camera playerCamera;

    private GameObject player;
    private CanvasGroup uiCanvasGroup;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        if (healthBarUI != null)
        {
            uiCanvasGroup = healthBarUI.GetComponent<CanvasGroup>();
            if (uiCanvasGroup == null)
            {
                uiCanvasGroup = healthBarUI.AddComponent<CanvasGroup>();
            }
        }

        SetBarVisibility(false);

        if (boss != null && healthSlider != null)
        {
            healthSlider.maxValue = boss.maxHealth;
            healthSlider.value = boss.maxHealth;
        }
    }

    void Update()
    {
        if (boss == null || player == null) return;

        float distance = Vector3.Distance(player.transform.position, boss.transform.position);

        // Προσθέτουμε fail-safe έλεγχο: αν η ζωή είναι σχεδόν μηδέν, τη θεωρούμε 0
        float actualHealth = boss.currentHealth;
        if (actualHealth < 0.1f) actualHealth = 0f;

        // Η μπάρα εμφανίζεται μόνο αν είμαστε στην απόσταση ΚΑΙ το Boss είναι ζωντανό
        if (distance <= displayRange && actualHealth > 0f)
        {
            SetBarVisibility(true);
            healthSlider.value = actualHealth;

            if (healthText != null)
            {
                int currentHPText = Mathf.Clamp(Mathf.RoundToInt(actualHealth), 0, Mathf.RoundToInt(boss.maxHealth));
                int maxHPText = Mathf.RoundToInt(boss.maxHealth);
                healthText.text = $"{currentHPText}/{maxHPText}";
            }
        }
        else
        {
            // Αν το Boss έπεσε στο 0, αναγκάζουμε τη μπάρα να δείξει 0 πριν κλείσει
            if (actualHealth <= 0f)
            {
                healthSlider.value = 0f;
                if (healthText != null)
                {
                    healthText.text = $"0/{Mathf.RoundToInt(boss.maxHealth)}";
                }
            }

            SetBarVisibility(false);
        }
    }

    private void SetBarVisibility(bool visible)
    {
        if (uiCanvasGroup != null)
        {
            uiCanvasGroup.alpha = visible ? 1f : 0f;
            uiCanvasGroup.blocksRaycasts = visible;
            uiCanvasGroup.interactable = visible;
        }
    }
}