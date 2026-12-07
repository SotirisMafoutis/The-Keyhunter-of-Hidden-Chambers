using UnityEngine;
using UnityEngine.Events;

public class KeyManager : MonoBehaviour
{
    public static KeyManager Instance;
    public int totalKeysRequired = 6;
    private int keysCollected = 0;

    public UnityEvent<int, int> onKeyCollected;
    public UnityEvent onAllKeysCollected;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CollectKey()
    {
        if (keysCollected >= totalKeysRequired) return;

        keysCollected++;
        onKeyCollected?.Invoke(keysCollected, totalKeysRequired);
        Debug.Log($"Keys: {keysCollected}/{totalKeysRequired}");

        if (keysCollected >= totalKeysRequired)
            onAllKeysCollected?.Invoke();
    }
    public void SetKeys(int amount)
    {
        keysCollected = Mathf.Max(0, amount);
        onKeyCollected?.Invoke(keysCollected, totalKeysRequired);
    }


    public void RefreshUI()
    {
        onKeyCollected?.Invoke(keysCollected, totalKeysRequired);
    }
    public void ResetKeys()
    {
        keysCollected = 0;
        onKeyCollected?.Invoke(keysCollected, totalKeysRequired);
    }

    public bool HasAllKeys() => keysCollected >= totalKeysRequired;
    public int GetKeysCollected() => keysCollected;
}