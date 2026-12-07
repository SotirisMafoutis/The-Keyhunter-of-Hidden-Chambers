using UnityEngine;

public class PauseButtonHandler : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject inGameSettingsPanel;

    public void Resume()
    {
        if (InputManager.Instance != null)
            InputManager.Instance.Resume();
    }

    public void OpenSettings()
    {
        Debug.Log($"OpenSettings! pausePanel={pausePanel?.name} settingsPanel={inGameSettingsPanel?.name}");
        if (pausePanel != null) pausePanel.SetActive(false);
        if (inGameSettingsPanel != null) inGameSettingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (inGameSettingsPanel != null) inGameSettingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}