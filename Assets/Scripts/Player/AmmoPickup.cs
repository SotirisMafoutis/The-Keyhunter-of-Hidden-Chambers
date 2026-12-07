using UnityEngine;

public class AmmoPickup : Interactable
{
    public int magazines = 1;

    void Awake()
    {
        promptMessage = "Press E to Pick Up Ammo";
        useEvents = false;
    }

    protected override void Interact()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerShooting ps = player.GetComponent<PlayerShooting>();
            if (ps != null)
            {
                ps.RefillAmmo(magazines);
                Debug.Log($"Picked up {magazines} magazines!");
            }
        }
        Destroy(gameObject);
    }
}