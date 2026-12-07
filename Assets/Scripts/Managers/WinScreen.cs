using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    public GameObject winScreenUI;

    void Start()
    {
        winScreenUI.SetActive(false);
    }

    public void ShowWinScreen()
    {
        winScreenUI.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        // Reset κλειδια
        if (KeyManager.Instance != null)
            KeyManager.Instance.ResetKeys();

        // Reset GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.ResetKeys();

        // Φορτωνει το L1 απο την αρχη
        SceneManager.LoadScene("L1");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}