using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;
    public static bool IsGameOver;

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private PlayerShooting playerShooting;
    [SerializeField] private PlayerMotor playerMotor;
    [SerializeField] private PlayerLook playerLook;

    private void Awake()
    {
        Instance = this;
        IsGameOver = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ShowGameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        gameOverPanel.SetActive(true);
        if (playerShooting) playerShooting.enabled = false;
        if (playerMotor) playerMotor.enabled = false;
        if (playerLook) playerLook.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        float alpha = 0f;
        fadeCanvasGroup.alpha = 0f;
        while (alpha < 1f)
        {
            alpha += Time.unscaledDeltaTime * 1f;
            fadeCanvasGroup.alpha = alpha;
            yield return null;
        }
    }
    public void RestartGame()
    {
        IsGameOver = false;
        Time.timeScale = 1f;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerShooting ps = player.GetComponent<PlayerShooting>();
            PlayerMotor pm = player.GetComponent<PlayerMotor>();
            PlayerLook pl = player.GetComponent<PlayerLook>();
            PlayerHealth ph = player.GetComponent<PlayerHealth>();
            PlayerInteract pi = player.GetComponent<PlayerInteract>();
            WeaponSystem ws = player.GetComponent<WeaponSystem>();

            if (ps) ps.enabled = true;
            if (pm) pm.enabled = true;
            if (pl) pl.enabled = true;
            if (pi) pi.enabled = true;
            if (ph) ph.RestoreHealth(ph.maxHealth);

            // Reset XP στο level start
            if (ws) ws.ResetXPToLevelStart();
        }

        // Reset κλειδια ΜΟΝΟ του τρεχοντος level
        // Αν δεν υπαρχει LevelManager (L3), δεν αφαιρει κλειδια
        LevelManager lm = FindObjectOfType<LevelManager>();
        if (lm != null && KeyManager.Instance != null)
        {
            int keysBeforeLevel = KeyManager.Instance.GetKeysCollected()
                - LevelManager.keysCollectedThisLevel;
            KeyManager.Instance.SetKeys(Mathf.Max(0, keysBeforeLevel));
        }

        // Reset μουσικη
        if (MusicManager.Instance != null)
            MusicManager.Instance.ResetToExploration();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}