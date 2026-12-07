using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private string firstLevelName = "L1";
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeSpeed = 1f;

    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button resumeButton;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        if (InputManager.Instance != null)
        {
            InputManager.Instance.onFoot.Disable();
            InputManager.Instance.isPaused = true;
        }

        bool gameInProgress = PlayerPrefs.HasKey("LastScene");

        if (playButton != null)
            playButton.interactable = !gameInProgress;
        if (resumeButton != null)
            resumeButton.interactable = gameInProgress;
    }

    public void PlayGame()
    {
        if (playButton != null && !playButton.interactable) return;

        PlayerPrefs.DeleteKey("LastScene");
        PlayerPrefs.Save();

        if (InputManager.Instance != null)
        {
            InputManager.Instance.isPaused = false;
            InputManager.Instance.onFoot.Enable();
        }

        StartCoroutine(FadeAndLoad(firstLevelName));
    }

    public void ResumeGame()
    {
        string lastScene = PlayerPrefs.GetString("LastScene", firstLevelName);
        Debug.Log($"Resuming to: {lastScene}");

        if (InputManager.Instance != null)
        {
            InputManager.Instance.isPaused = false;
            InputManager.Instance.onFoot.Enable();
        }

        StartCoroutine(FadeAndLoad(lastScene));
    }

    public void QuitGame()
    {
        Debug.Log("Quit!");
        Application.Quit();
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        
        AudioSource menuMusic = GameObject.Find("MainMenuMusic")?.GetComponent<AudioSource>();
        if (menuMusic != null) menuMusic.Stop();

        float alpha = 1f;
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime * fadeSpeed;
            if (canvasGroup != null)
                canvasGroup.alpha = alpha;
            yield return null;
        }
        SceneManager.LoadScene(sceneName);
    }
}