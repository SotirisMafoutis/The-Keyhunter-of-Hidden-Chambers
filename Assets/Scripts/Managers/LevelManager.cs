using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private float waitBeforeLoad = 5f;

    [Header("Enemies")]
    private int normalEnemies = 0;
    private int secretEnemies = 0;

    [Header("Keys")]
    private bool hasNormalKey = false;
    private bool hasSecretKey = false;
    public static int keysCollectedThisLevel = 0;

    [Header("Secret Room")]
    [SerializeField] private GameObject secretRoomTrigger;
    private bool playerEnteredSecretRoom = false;
    private bool secretRoomTimerActive = false;
    private float secretRoomTimer = 0f;
    private float secretRoomTimeLimit = 30f;

    private bool levelCompleteStarted = false;

    void Start()
    {
        keysCollectedThisLevel = 0;
        levelCompleteStarted = false;

        Enemy[] allEnemies = FindObjectsOfType<Enemy>();
        foreach (Enemy e in allEnemies)
        {
            EnemyHealth eh = e.GetComponent<EnemyHealth>();
            if (eh != null)
            {
                if (e.isSecretRoomEnemy) secretEnemies++;
                else normalEnemies++;
            }
        }

        Debug.Log($"Normal enemies: {normalEnemies} Secret enemies: {secretEnemies}");

        // Áí å÷åé ðáñåé secret key áðï ÏÐÏÉÏÄÇÐÏÔÅ level
        if (GameManager.Instance != null && GameManager.Instance.HasAnySecretKey())
            HideSecretKey();
    }

    void Update()
    {
        if (secretRoomTimerActive)
        {
            secretRoomTimer += Time.deltaTime;
        }
    }

    public void NormalEnemyKilled()
    {
        normalEnemies--;
        Debug.Log($"Normal enemies remaining: {normalEnemies}");
        CheckLevelComplete();
    }

    public void SecretEnemyKilled()
    {
        secretEnemies--;
        Debug.Log($"Secret enemies remaining: {secretEnemies}");
        CheckLevelComplete();
    }

    public void NormalKeyCollected()
    {
        keysCollectedThisLevel++;
        hasNormalKey = true;
        Debug.Log("Normal key collected!");
        CheckLevelComplete();
    }

    public void SecretKeyCollected()
    {
        keysCollectedThisLevel++;
        hasSecretKey = true;
        if (GameManager.Instance != null)
            GameManager.Instance.AddSecretKey(GetCurrentLevelIndex());
        Debug.Log("Secret key collected!");
        CheckLevelComplete();
    }

    public void PlayerEnteredSecretRoom()
    {
        if (playerEnteredSecretRoom) return;
        playerEnteredSecretRoom = true;
        secretRoomTimerActive = true;
        levelCompleteStarted = false;
        StopAllCoroutines();
        Debug.Log("Player entered secret room! 30s timer started.");
    }

    private void CheckLevelComplete()
    {
        bool normalEnemiesDead = normalEnemies <= 0;
        bool normalKeyGot = hasNormalKey;

        if (!normalEnemiesDead || !normalKeyGot) return;

        if (playerEnteredSecretRoom)
        {
            if (secretRoomTimer < secretRoomTimeLimit)
            {
                if (secretEnemies <= 0 && hasSecretKey)
                {
                    secretRoomTimerActive = false;
                    StartCoroutine(LoadNextLevel());
                }
                return;
            }
        }

        if (!levelCompleteStarted)
        {
            levelCompleteStarted = true;
            StartCoroutine(WaitBeforeLoadCoroutine());
        }
    }

    private IEnumerator WaitBeforeLoadCoroutine()
    {
        // Áí å÷åé çäç ðáñåé secret key áðï ÏÐÏÉÏÄÇÐÏÔÅ level
        bool alreadyHasSecretKey = hasSecretKey ||
            (GameManager.Instance != null && GameManager.Instance.HasAnySecretKey());

        if (alreadyHasSecretKey)
        {
            StartCoroutine(LoadNextLevel());
            yield break;
        }

        PlayerUI ui = FindObjectOfType<PlayerUI>();
        if (ui != null)
            ui.StartCoroutine(ui.ShowTempMessage(
                "Level Complete! Secret Room available!", 3f));

        yield return new WaitForSeconds(waitBeforeLoad);

        if (playerEnteredSecretRoom && secretRoomTimer < secretRoomTimeLimit)
        {
            levelCompleteStarted = false;
            yield break;
        }

        StartCoroutine(LoadNextLevel());
    }

    private IEnumerator LoadNextLevel()
    {
        Debug.Log("Loading next level...");
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(nextSceneName);
    }

    private void HideSecretKey()
    {
        GameObject secretKey = GameObject.FindGameObjectWithTag("SecretKey");
        if (secretKey != null)
        {
            secretKey.SetActive(false);
            Debug.Log("Secret key hidden - already collected!");
        }

        if (secretRoomTrigger != null)
            secretRoomTrigger.SetActive(false);
    }

    private int GetCurrentLevelIndex()
    {
        return SceneManager.GetActiveScene().buildIndex;
    }
}