using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class InventorySystem : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private Transform weaponSlotContainer;
    [SerializeField] private GameObject weaponSlotPrefab;

    [Header("References")]
    [SerializeField] private WeaponSystem weaponSystem;
    [SerializeField] private InputManager inputManager;

    private bool isOpen = false;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        inventoryPanel = null;
        weaponSlotContainer = null;

        Canvas[] canvases = Resources.FindObjectsOfTypeAll<Canvas>();
        foreach (Canvas c in canvases)
        {
            if (c == null) continue;

            Transform ip = c.transform.Find("InventoryPanel");
            if (ip != null) inventoryPanel = ip.gameObject;

            Transform wsc = ip?.Find("WeaponSlotContainer");
            if (wsc != null) weaponSlotContainer = wsc;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            weaponSystem = player.GetComponent<WeaponSystem>();
            inputManager = player.GetComponent<InputManager>();
        }

        isOpen = false;
        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);
    }
    void Start()
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);
        isOpen = false;
    }

    void Update()
    {
        if (inputManager != null && inputManager.onFoot.Inventory.triggered)
        {
            if (isOpen) CloseInventory();
            else OpenInventory();
        }
    }

    private void OpenInventory()
    {
        // Ξαναψαχνει τα panels αν εχουν χαθει
        if (inventoryPanel == null || weaponSlotContainer == null)
        {
            Canvas[] canvases = Resources.FindObjectsOfTypeAll<Canvas>();
            foreach (Canvas c in canvases)
            {
                if (inventoryPanel == null)
                {
                    Transform ip = c.transform.Find("InventoryPanel");
                    if (ip != null) inventoryPanel = ip.gameObject;
                }
                if (weaponSlotContainer == null)
                {
                    Transform wsc = c.transform.Find("WeaponSlotContainer");
                    if (wsc != null) weaponSlotContainer = wsc;
                }
            }
        }


        if (inventoryPanel == null || weaponSlotContainer == null) return;

        isOpen = true;
        inventoryPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (InputManager.Instance != null)
            InputManager.Instance.isPaused = true;
        RefreshInventory();
    }
    private void CloseInventory()
    {
        isOpen = false;
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (InputManager.Instance != null)
            InputManager.Instance.isPaused = false;
    }

    private void RefreshInventory()
    {
        if (weaponSlotContainer == null) return;

        // Διαγραφη παλιων slots
        List<GameObject> toDelete = new List<GameObject>();
        foreach (Transform child in weaponSlotContainer)
            toDelete.Add(child.gameObject);
        foreach (GameObject obj in toDelete)
            Destroy(obj);

        int currentLevel = weaponSystem.GetCurrentLevel();

        for (int i = 0; i < currentLevel; i++)
        {
            GameObject slot = Instantiate(weaponSlotPrefab, weaponSlotContainer);
            WeaponSlotUI slotUI = slot.GetComponent<WeaponSlotUI>();

            if (slotUI != null)
            {
                int weaponIndex = i;
                Sprite icon = weaponSystem.GetWeaponIcon(i);
                slotUI.Setup(
                    weaponSystem.GetWeaponName(i),
                    i == weaponSystem.GetCurrentWeaponIndex(),
                    icon,
                    () =>
                    {
                        weaponSystem.EquipWeaponByIndex(weaponIndex);
                        CloseInventory();
                    }
                );
            }
        }
    }
}