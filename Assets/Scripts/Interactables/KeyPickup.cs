using UnityEngine;

public class KeyPickup : Interactable
{
    public enum KeyType { Normal, Secret }

    [Header("Key Settings")]
    public KeyType keyType = KeyType.Normal;

    private LevelManager levelManager;

    private void Awake()
    {
        promptMessage = keyType == KeyType.Secret
            ? "Pick up Secret Key [E]"
            : "Pick up Key [E]";
    }

    private void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
    }

    protected override void Interact()
    {
        Debug.Log("Key picked up!");

        if (KeyManager.Instance != null)
        {
            KeyManager.Instance.CollectKey();
            PlayerUI playerUI = FindObjectOfType<PlayerUI>();
            if (playerUI != null)
                playerUI.UpdateKeys(KeyManager.Instance.GetKeysCollected(), KeyManager.Instance.totalKeysRequired);
        }

        if (levelManager != null)
        {
            if (keyType == KeyType.Normal)
                levelManager.NormalKeyCollected();
            else
                levelManager.SecretKeyCollected();
        }

        Destroy(gameObject);
    }
}