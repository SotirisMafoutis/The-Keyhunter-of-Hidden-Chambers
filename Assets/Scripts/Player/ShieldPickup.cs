using UnityEngine;

public class ShieldPickup : Interactable // Κληρονομεί από το ίδιο class όπως το HealPickup
{
    public float shieldAmount = 100f;

    protected override void Interact()
    {
        // Βρίσκει τον παίκτη
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.AddShield(shieldAmount);
        }

        // Εξαφανίζει το κουτί ακριβώς όπως το HealPickup
        Destroy(gameObject);
    }
}