using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private Image xpBar;
    private bool isShowingTempMessage = false;

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu") return;
        StartCoroutine(FindUIDelayed());
    }

    private IEnumerator FindUIDelayed()
    {
        // Περιμενει 3 frames για να φορτωθει το Canvas
        yield return null;
        yield return null;
        yield return null;

        promptText = null;
        ammoText = null;
        keyText = null;
        xpBar = null;

        promptText = GameObject.Find("PromtText")?.GetComponent<TextMeshProUGUI>();
        ammoText = GameObject.Find("AmmoText")?.GetComponent<TextMeshProUGUI>();
        keyText = GameObject.Find("keyText")?.GetComponent<TextMeshProUGUI>();
        if (keyText == null) keyText = GameObject.Find("KeyText")?.GetComponent<TextMeshProUGUI>();
        xpBar = GameObject.Find("xpBar")?.GetComponent<Image>();
        if (xpBar == null) xpBar = GameObject.Find("XpBar")?.GetComponent<Image>();

        if (xpBar != null) xpBar.fillAmount = 0f;
        if (promptText != null) promptText.text = string.Empty;

        if (KeyManager.Instance != null)
            UpdateKeys(KeyManager.Instance.GetKeysCollected(), KeyManager.Instance.totalKeysRequired);

        // Ενημερωνει αμμο
        PlayerShooting ps = GetComponent<PlayerShooting>();
        if (ps != null) ps.UpdateAmmoUI();
    }

    public void UpdateText(string promptMessage)
    {
        if (isShowingTempMessage) return;
        if (promptText != null)
            promptText.text = promptMessage;
    }

    public IEnumerator ShowTempMessage(string message, float duration)
    {
        isShowingTempMessage = true;
        if (promptText != null)
            promptText.text = message;
        yield return new WaitForSeconds(duration);
        isShowingTempMessage = false;
        if (promptText != null)
            promptText.text = string.Empty;
    }

    public void UpdateAmmo(int currentAmmo, int magazineSize, int magazines)
    {
        if (ammoText != null)
            ammoText.text = $"{currentAmmo} / {magazines}";
    }

    public void UpdateKeys(int collected, int total)
    {
        if (keyText != null)
            keyText.text = $"Keys: {collected}/{total}";
    }

    public void UpdateXP(int currentXP, int nextLevelXP)
    {
        if (xpBar != null && nextLevelXP > 0)
            xpBar.fillAmount = (float)currentXP / nextLevelXP;
    }
}