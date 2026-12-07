using UnityEngine;

public class FinalBossDoor : Interactable
{
    public GameObject bossPrefab;
    public Transform bossSpawnPoint;

    void Start()
    {
        promptMessage = "Locked — Find all 6 keys";
    }

    void Update()
    {
        // Αλλάζει το μήνυμα ανάλογα με τα κλειδιά
        if (KeyManager.Instance.HasAllKeys())
            promptMessage = "Open Door [E]";
        else
        {
            int remaining = KeyManager.Instance.totalKeysRequired
                          - KeyManager.Instance.GetKeysCollected();
            promptMessage = $"Need {remaining} more keys";
        }
    }

    protected override void Interact()
    {
        if (!KeyManager.Instance.HasAllKeys()) return;

        // Ανοίγει η πόρτα
        gameObject.SetActive(false);

        // Spawns ο boss
        if (bossPrefab != null && bossSpawnPoint != null)
            Instantiate(bossPrefab, bossSpawnPoint.position, bossSpawnPoint.rotation);
    }
}