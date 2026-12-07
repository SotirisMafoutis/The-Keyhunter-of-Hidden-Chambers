using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;
    private PlayerInput playerInput;
    public PlayerInput.OnFootActions onFoot;
    private PlayerMotor motor;
    private PlayerLook look;
    private GameObject pausePanel;
    public bool isPaused = false;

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
            return;
        }

        playerInput = new PlayerInput();
        onFoot = playerInput.OnFoot;
        motor = GetComponent<PlayerMotor>();
        look = GetComponent<PlayerLook>();
        onFoot.Jump.performed += ctx => motor.Jump();
        onFoot.Sprint.performed += ctx => motor.Sprint(true);
        onFoot.Sprint.canceled += ctx => motor.Sprint(false);
        onFoot.Crouch.performed += ctx => motor.Crouch(true);
        onFoot.Crouch.canceled += ctx => motor.Crouch(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void FixedUpdate()
    {
        if (!isPaused)
        {
            if (motor == null || !motor.enabled)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    motor = player.GetComponent<PlayerMotor>();
            }
            if (motor != null && motor.enabled)
                motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
        }
    }

    private void LateUpdate()
    {
        if (!isPaused)
        {
            if (look == null || !look.enabled)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    look = player.GetComponent<PlayerLook>();
            }
            if (look != null && look.enabled)
                look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }

        if (Input.GetMouseButtonDown(0) &&
            Cursor.lockState == CursorLockMode.None &&
            !isPaused &&
            Time.timeScale > 0f)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private GameObject FindPausePanel()
    {
        Canvas[] canvases = Resources.FindObjectsOfTypeAll<Canvas>();
        foreach (Canvas c in canvases)
        {
            Transform pp = c.transform.Find("PausePanel");
            if (pp != null)
                return pp.gameObject;
        }
        return null;
    }

    private void Pause()
    {
        isPaused = true;
        pausePanel = FindPausePanel();
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);

        // Κλεινει και το InGameSettingsPanel αν ειναι ανοιχτο
        GameObject settingsPanel = GameObject.Find("InGameSettingsPanel");
        if (settingsPanel != null) settingsPanel.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void GoToMainMenu()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("LastScene", currentScene);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        SceneManager.LoadScene("MainMenu");
    }

    private void OnEnable()
    {
        if (playerInput != null)
            onFoot.Enable();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        if (playerInput != null)
            onFoot.Disable();
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        pausePanel = null;
        isPaused = false;
        Time.timeScale = 1f;

        if (scene.name != "MainMenu")
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                PlayerLook pl = player.GetComponent<PlayerLook>();
                PlayerMotor pm = player.GetComponent<PlayerMotor>();
                PlayerShooting ps = player.GetComponent<PlayerShooting>();
                if (pl != null) { pl.enabled = true; look = pl; }
                if (pm != null) { pm.enabled = true; motor = pm; }
                if (ps != null) ps.enabled = true;

                // Ενεργοποιει την καμερα
                Camera cam = player.GetComponentInChildren<Camera>(true);
                if (cam != null) cam.enabled = true;
            }

            onFoot.Enable();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            onFoot.Disable();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}