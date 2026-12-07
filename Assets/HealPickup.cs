using UnityEngine;

public class HealPickup : Interactable
{
    public int healAmount = 20;

    void Awake()
    {
        promptMessage = "Press E to Heal";
        useEvents = false;
    }

    protected override void Interact()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerHealth ph = player.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.RestoreHealth(healAmount);
                Debug.Log($"Healed {healAmount}!");
            }
        }
        Destroy(gameObject);
    }
}