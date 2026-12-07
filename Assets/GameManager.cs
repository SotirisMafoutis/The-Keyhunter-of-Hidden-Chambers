using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Keys")]
    public int collectedKeys = 0;
    public int totalKeys = 4;
    private HashSet<int> levelsWithSecretKey = new HashSet<int>();
   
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

    public void AddKey()
    {
        collectedKeys++;
        Debug.Log($"Keys: {collectedKeys}/{totalKeys}");
    }

    public void ResetKeys()
    {
        collectedKeys = 0;
        levelsWithSecretKey.Clear(); // reset και τα secret keys
    }

    public void AddSecretKey(int levelIndex)
    {
        levelsWithSecretKey.Add(levelIndex);
    }

    public bool HasSecretKeyFromLevel(int levelIndex)
    {
        return levelsWithSecretKey.Contains(levelIndex);
    }
    public bool HasAnySecretKey()
    {
        return levelsWithSecretKey.Count > 0;
    }
}