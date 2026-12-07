using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WeaponSystem : MonoBehaviour
{
    [Header("Weapons")]
    [SerializeField] private GameObject[] weaponPrefabs;
    [SerializeField] private Transform weaponHolder;

    [Header("Arms")]
    [SerializeField] private Transform armsHolder;

    [Header("XP")]
    private int currentXP = 0;
    private int currentLevel = 1;
    private int[] xpThresholds = { 0, 100, 250, 650, 850 };

    private GameObject currentWeapon;
    private WeaponHandler currentHandler;
    private PlayerShooting playerShooting;
    private PlayerUI playerUI;
    private int xpAtLevelStart = 0;

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        xpAtLevelStart = currentXP;
        Debug.Log($"Scene loaded! xpAtLevelStart = {xpAtLevelStart}");
    }

    void Start()
    {
        xpAtLevelStart = currentXP;
        playerShooting = GetComponent<PlayerShooting>();
        playerUI = GetComponent<PlayerUI>();

        foreach (Transform child in weaponHolder)
            Destroy(child.gameObject);

        EquipWeapon(0);
        playerUI.UpdateXP(0, GetXPForNextLevel());

        if (armsHolder != null)
        {
            armsHolder.localPosition = currentHandler.armsPositionOffset;
            armsHolder.localRotation = Quaternion.Euler(currentHandler.armsRotationOffset);
        }
        else
        {
            Debug.LogWarning("armsHolder is NULL!");
        }
    }

    public void AddXP(int amount)
    {
        currentXP += amount;
        playerUI.UpdateXP(currentXP, GetXPForNextLevel());

        if (currentLevel < xpThresholds.Length)
        {
            if (currentXP >= xpThresholds[currentLevel])
                LevelUp(currentLevel + 1);
        }
    }

    private void LevelUp(int newLevel)
    {
        currentLevel = newLevel;
        Debug.Log($"Level Up! Level {currentLevel}");
        EquipWeapon(currentLevel - 1);
        playerUI.UpdateXP(currentXP, GetXPForNextLevel());
    }

    private void EquipWeapon(int index)
    {
        if (index >= weaponPrefabs.Length) return;

        foreach (Transform child in weaponHolder)
            Destroy(child.gameObject);

        currentWeapon = Instantiate(weaponPrefabs[index], weaponHolder);
        currentHandler = currentWeapon.GetComponent<WeaponHandler>();

        if (currentHandler != null)
        {
            currentHandler.armsHolder = armsHolder;

            currentWeapon.transform.localPosition = currentHandler.positionOffset;
            currentWeapon.transform.localRotation = Quaternion.Euler(currentHandler.rotationOffset);
            currentWeapon.transform.localScale = currentHandler.scaleOverride;

            playerShooting.SetWeaponHandler(currentHandler);
            playerShooting.damage = currentHandler.damage;
            playerShooting.fireRate = currentHandler.fireRate;
            playerShooting.reloadTime = currentHandler.reloadTime;
            playerShooting.shootDistance = currentHandler.shootDistance;
            playerShooting.isAutomatic = currentHandler.isAutomatic;
            playerShooting.isShotgun = currentHandler.isShotgun;
            playerShooting.pelletsCount = currentHandler.pelletsCount;
            playerShooting.spreadAngle = currentHandler.spreadAngle;
            playerShooting.bulletPrefab = currentHandler.bulletPrefab;
            playerShooting.bulletSpeed = currentHandler.bulletSpeed;
            playerShooting.magazineSize = currentHandler.magazineSize;
            playerShooting.maxMagazines = currentHandler.maxMagazines;
            playerShooting.gunBarrel = currentHandler.gunBarrel != null
                ? currentHandler.gunBarrel
                : currentWeapon.transform;

            if (armsHolder != null)
            {
                armsHolder.localPosition = currentHandler.armsPositionOffset;
                armsHolder.localRotation = Quaternion.Euler(currentHandler.armsRotationOffset);
            }

            Debug.Log($"Equipped: {currentHandler.weaponName} | Damage: {currentHandler.damage} | Level: {currentLevel}");
        }

        playerShooting.ResetAmmo();
    }

    public void ResetXPToLevelStart()
    {
        currentXP = xpAtLevelStart;
        for (int i = xpThresholds.Length - 1; i >= 0; i--)
        {
            if (currentXP >= xpThresholds[i])
            {
                currentLevel = i + 1;
                EquipWeapon(currentLevel - 1);
                break;
            }
        }
        if (playerUI != null)
            playerUI.UpdateXP(currentXP, GetXPForNextLevel());
        Debug.Log($"XP reset to: {currentXP} Level: {currentLevel}");
    }

    public int GetCurrentLevel() => currentLevel;
    public int GetCurrentXP() => currentXP;
    public int GetXPForNextLevel() => currentLevel < xpThresholds.Length ? xpThresholds[currentLevel] : -1;
    public string GetCurrentWeaponName() => currentHandler != null ? currentHandler.weaponName : "None";
    public int GetCurrentWeaponIndex() => currentLevel - 1;

    public string GetWeaponName(int index)
    {
        if (index < weaponPrefabs.Length)
        {
            WeaponHandler wh = weaponPrefabs[index].GetComponent<WeaponHandler>();
            if (wh != null) return wh.weaponName;
            return weaponPrefabs[index].name;
        }
        return "Unknown";
    }

    public void EquipWeaponByIndex(int index)
    {
        if (index < currentLevel)
            EquipWeapon(index);
    }

    public Sprite GetWeaponIcon(int index)
    {
        if (index < weaponPrefabs.Length)
        {
            WeaponHandler wh = weaponPrefabs[index].GetComponent<WeaponHandler>();
            if (wh != null) return wh.weaponIcon;
        }
        return null;
    }
}