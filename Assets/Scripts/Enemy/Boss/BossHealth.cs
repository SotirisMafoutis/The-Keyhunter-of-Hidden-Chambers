using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
    public enum BodyPart { Head, Body, Legs }

    [Header("Part Settings")]
    public BodyPart bodyPart;
    public float damageMultiplier = 1f;

    private FinalBoss boss;

    void Start()
    {
        // Προσπάθεια εύρεσης στην εκκίνηση
        FindBossReference();
    }

    public void TakeDamage(int amount)
    {
        // Αν για κάποιο λόγο το boss είναι null, ξαναψάχνουμε τώρα (Fail-safe)
        if (boss == null)
        {
            FindBossReference();
        }

        if (boss != null)
        {
            float finalDamage = amount * damageMultiplier;
            boss.TakeDamage(finalDamage);
            Debug.Log($"[BossHealth] Sent {finalDamage} damage to FinalBoss from {bodyPart}!");
        }
        else
        {
            Debug.LogError($"[BossHealth] CRITICAL: Could not find FinalBoss script in parents of {gameObject.name}!");
        }
    }

    private void FindBossReference()
    {
        // Ψάχνει παντού, ξεκινώντας από το πιο πάνω parent (root) και πηγαίνοντας προς τα κάτω
        boss = transform.root.GetComponentInChildren<FinalBoss>();

        if (boss == null)
        {
            // Fail-safe αν το Boss δεν είναι στο root
            boss = GetComponentInParent<FinalBoss>();
        }
    }
}