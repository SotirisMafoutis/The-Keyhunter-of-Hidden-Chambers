using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerShooting : MonoBehaviour
{
    private Camera cam;
    private InputManager inputManager;
    private PlayerUI playerUI;

    public GameObject bulletPrefab;
    public Transform gunBarrel;
    public float bulletSpeed = 150f;
    public float fireRate = 0.2f;
    public float reloadTime = 1.5f;
    public int damage = 25;
    public float shootDistance = 100f;
    public bool isAutomatic = false;
    public bool isShotgun = false;
    public int pelletsCount = 8;
    public float spreadAngle = 15f;

    [Header("Magazine System")]
    public int magazineSize = 12;
    public int maxMagazines = 3;

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneResetAmmo;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneResetAmmo;

    private int currentAmmo;
    private int currentMagazines;
    private float nextFireTime = 0f;
    private bool isReloading = false;
    private WeaponHandler currentWeaponHandler;

    void Awake()
    {
        playerUI = GetComponent<PlayerUI>();
    }

    void Start()
    {
        cam = GetComponent<PlayerLook>().cam;
        inputManager = GetComponent<InputManager>();
        ResetAmmo();
    }

    public void SetWeaponHandler(WeaponHandler wh)
    {
        currentWeaponHandler = wh;
    }

    void Update()
    {
        if (inputManager.isPaused) return;

        bool firePressed = isAutomatic
            ? inputManager.onFoot.Fire.ReadValue<float>() > 0.5f
            : inputManager.onFoot.Fire.triggered;

        // Interrupt reload ΜΟΝΟ για shotgun
        if (isReloading && isShotgun && firePressed && currentAmmo > 0)
        {
            StopAllCoroutines();
            isReloading = false;
            if (currentWeaponHandler != null)
                currentWeaponHandler.StopReloadSound();
        }

        if (isReloading) return;

        if (inputManager.onFoot.Reload.triggered)
        {
            if (currentAmmo < magazineSize && currentMagazines > 0)
                StartCoroutine(Reload());
            else if (currentMagazines <= 0)
                Debug.Log("No Ammo!");
            return;
        }

        if (currentAmmo <= 0)
        {
            if (currentMagazines > 0)
                StartCoroutine(Reload());
            else
                Debug.Log("No Ammo!");
            return;
        }

        if (firePressed && Time.time >= nextFireTime)
        {
            if (isShotgun) ShootShotgun();
            else Shoot();
        }
    }

    private void HandleHit(RaycastHit hitInfo)
    {
        BossHealth bossHitBox = hitInfo.collider.GetComponent<BossHealth>();
        FinalBoss targetBoss = hitInfo.collider.GetComponentInParent<FinalBoss>();

        // Fail-safe αν το FinalBoss είναι στο root
        if (targetBoss == null)
        {
            targetBoss = hitInfo.collider.transform.root.GetComponentInChildren<FinalBoss>();
        }

        if (targetBoss != null)
        {
            float multiplier = 1f;
            string partName = "Main Body";

            // Αν χτυπήσαμε συγκεκριμένο μέλος που έχει BossHealth, παίρνουμε το multi του
            if (bossHitBox != null)
            {
                multiplier = bossHitBox.damageMultiplier;
                partName = bossHitBox.bodyPart.ToString();
            }

            float totalDamage = damage * multiplier;

            Debug.Log($"[HandleHit -> BOSS] Found Boss! Part: {partName}, Multiplier: {multiplier}x, Final Damage: {totalDamage}");

            // Στέλνουμε τη ζημιά στο Boss
            targetBoss.TakeDamage(totalDamage);
            return; 
        }

        
        HitBox regularHitBox = hitInfo.collider.GetComponent<HitBox>();
        EnemyHealth regularEnemy = hitInfo.collider.GetComponentInParent<EnemyHealth>();

        if (regularEnemy != null || regularHitBox != null)
        {
            if (regularEnemy == null && regularHitBox != null)
            {
                regularEnemy = regularHitBox.GetComponentInParent<EnemyHealth>();
            }

            if (regularEnemy != null)
            {
                float multiplier = (regularHitBox != null) ? regularHitBox.GetMultiplier() : 1f;
                int finalDamage = Mathf.RoundToInt(damage * multiplier);
                string partName = (regularHitBox != null) ? regularHitBox.bodyPart.ToString() : "Body";

                regularEnemy.TakeDamage(finalDamage);
                Debug.Log($"[HandleHit -> ENEMY] Hit Enemy {partName}! Damage: {finalDamage}");
                return;
            }
        }
    }

    private void Shoot()
    {
        nextFireTime = Time.time + fireRate;
        currentAmmo--;
        UpdateAmmoUI();

        if (currentWeaponHandler != null)
        {
            currentWeaponHandler.PlayFireAnimation();
            currentWeaponHandler.PlayFireSound();
        }

        int layerMask = ~LayerMask.GetMask("Player");
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hitInfo;
       

        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hitInfo, shootDistance, layerMask))
        {
            Debug.Log("HIT: " + hitInfo.collider.gameObject.name);
            targetPoint = hitInfo.point;
            HandleHit(hitInfo);
        }
        else
        {
            Debug.Log("MISS - nothing hit");
            targetPoint = ray.origin + ray.direction * shootDistance;
        }

        SpawnBullet(targetPoint);
    }

    private void ShootShotgun()
    {
        nextFireTime = Time.time + fireRate;
        currentAmmo--;
        UpdateAmmoUI();

        if (currentWeaponHandler != null)
        {
            currentWeaponHandler.PlayFireAnimation();
            currentWeaponHandler.PlayFireSound();
        }

        int layerMask = ~LayerMask.GetMask("Player");

        for (int i = 0; i < pelletsCount; i++)
        {
            Vector3 spread = new Vector3(
                Random.Range(-spreadAngle, spreadAngle),
                Random.Range(-spreadAngle, spreadAngle),
                0
            );
            Vector3 spreadDir = Quaternion.Euler(spread) * cam.transform.forward;
            Ray ray = new Ray(cam.transform.position, spreadDir);
            RaycastHit hitInfo;

            Vector3 targetPoint;
            if (Physics.Raycast(ray, out hitInfo, shootDistance, layerMask))
            {
                targetPoint = hitInfo.point;
                HandleHit(hitInfo);
            }
            else
            {
                targetPoint = ray.origin + ray.direction * shootDistance;
            }

            SpawnBullet(targetPoint);
        }
    }

    private void SpawnBullet(Vector3 targetPoint)
    {
        if (bulletPrefab == null || gunBarrel == null) return;
        Vector3 dir = (targetPoint - gunBarrel.position).normalized;
        GameObject bullet = Instantiate(bulletPrefab, gunBarrel.position, Quaternion.FromToRotation(Vector3.up, dir));
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null) rb.velocity = dir * bulletSpeed;
        Destroy(bullet, 3f);
    }

    public void UpdateAmmoUI()
    {
        if (playerUI == null) playerUI = GetComponent<PlayerUI>();
        if (playerUI != null)
        {
            playerUI.UpdateAmmo(currentAmmo, magazineSize, currentMagazines);
        }
    }

    public void ResetAmmo()
    {
        currentAmmo = magazineSize;
        currentMagazines = maxMagazines;
        isReloading = false;
        UpdateAmmoUI();
    }

    private IEnumerator Reload()
    {
        isReloading = true;
        if (playerUI != null) playerUI.UpdateText("Reloading...");

        if (currentWeaponHandler != null)
        {
            if (isShotgun)
            {
                float timePerBullet = currentWeaponHandler.shotgunInsertSound != null
                    ? currentWeaponHandler.shotgunInsertSound.length / 8f
                    : 0.5f;

                // Βαζει μια σφαιρα καθε φορα
                while (currentAmmo < magazineSize && currentMagazines > 0)
                {
                    // Παιζει ηχο για μια σφαιρα
                    if (currentWeaponHandler.audioSource != null && currentWeaponHandler.shotgunInsertSound != null)
                    {
                        currentWeaponHandler.audioSource.clip = currentWeaponHandler.shotgunInsertSound;
                        currentWeaponHandler.audioSource.time = (currentAmmo) * timePerBullet;
                        currentWeaponHandler.audioSource.Play();
                    }

                    yield return new WaitForSeconds(timePerBullet);

                    // Προσθετει τη σφαιρα
                    currentAmmo++;
                    UpdateAmmoUI();

                    // Αν γεμισε ο γεμιστηρας, σταματα
                    if (currentAmmo >= magazineSize) break;
                }

                currentMagazines--;

                // Ηχος pump στο τελος
                if (currentWeaponHandler.shotgunEndSound != null)
                    currentWeaponHandler.audioSource.PlayOneShot(currentWeaponHandler.shotgunEndSound);
            }
            else
            {
                currentWeaponHandler.PlayReloadSound();
                yield return new WaitForSeconds(reloadTime);
                currentAmmo = magazineSize;
                currentMagazines--;
            }
        }
        else
        {
            yield return new WaitForSeconds(reloadTime);
            currentAmmo = magazineSize;
            currentMagazines--;
        }

        isReloading = false;
        UpdateAmmoUI();
    }
    public void RefillAmmo(int magazines)
    {
        StopAllCoroutines();
        currentMagazines += magazines;
        currentAmmo = magazineSize;
        isReloading = false;

        Debug.Log($"[RefillAmmo] currentMagazines={currentMagazines} maxMagazines={maxMagazines}");

        // Verify αμεσως μετα
        StartCoroutine(VerifyAmmo());
    }
    private IEnumerator VerifyAmmo()
    {
        yield return new WaitForSeconds(0.1f);
        Debug.Log($"[VerifyAmmo after 0.1s] currentMagazines={currentMagazines}");
        UpdateAmmoUI();
    }

    private void OnSceneResetAmmo(Scene scene, LoadSceneMode mode)
    {
        
        ResetAmmo();
    }
}
