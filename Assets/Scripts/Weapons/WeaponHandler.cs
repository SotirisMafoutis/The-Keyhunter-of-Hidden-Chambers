using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class WeaponHandler : MonoBehaviour
{
    [Header("Weapon Info")]
    public string weaponName;
    public int damage = 25;
    public float fireRate = 0.2f;
    public float reloadTime = 1.5f;
    public float shootDistance = 100f;
    public bool isAutomatic = false;
    public bool isShotgun = false;

    [Header("Magazine Settings")]
    public int magazineSize = 12;
    public int maxMagazines = 3;

    [Header("Shotgun Settings")]
    public int pelletsCount = 8;
    public float spreadAngle = 15f;

    [Header("Shotgun Reload")]
    public AudioClip shotgunInsertSound;  
    public AudioClip shotgunEndSound;
    
    public float insertInterval = 0.5f;  

    [Header("Visual")]
    public Transform gunBarrel;
    public GameObject bulletPrefab;
    public float bulletSpeed = 150f;
    public Vector3 positionOffset;
    public Vector3 rotationOffset;
    public Vector3 scaleOverride = Vector3.one;

    [Header("Arms")]
    public Vector3 armsPositionOffset;
    public Vector3 armsRotationOffset;
    [HideInInspector] public Transform armsHolder;

    [HideInInspector] public Animator weaponAnimator;

    [Header("Audio")]
    public AudioClip fireSound;
    public float fireSoundDuration = 0.1f;
    public AudioSource audioSource;
    private AudioSource reloadAudioSource;
    public AudioClip reloadSound;
    private Coroutine stopSoundCoroutine;

    [Header("Inventory")]
    public Sprite weaponIcon;

    void Start()
    {
        weaponAnimator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        reloadAudioSource = gameObject.AddComponent<AudioSource>();

        ApplyOffsets();
    }

    void Update()
    {
        ApplyOffsets();
    }

    public void ApplyOffsets()
    {
        transform.localPosition = positionOffset;
        transform.localRotation = Quaternion.Euler(rotationOffset);
        transform.localScale = scaleOverride;

        if (armsHolder != null)
        {
            armsHolder.localPosition = armsPositionOffset;
            armsHolder.localRotation = Quaternion.Euler(armsRotationOffset);
        }
    }

    public void PlayFireAnimation()
    {
        if (weaponAnimator != null)
            weaponAnimator.SetTrigger("Fire");
    }

    public void PlayFireSound()
    {
        if (audioSource == null || fireSound == null) return;
        if (stopSoundCoroutine != null)
            StopCoroutine(stopSoundCoroutine);
        audioSource.PlayOneShot(fireSound);
        stopSoundCoroutine = StartCoroutine(StopSoundAfter(fireSoundDuration));
    }
    private IEnumerator StopSoundAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        audioSource.Stop();
    }
    public void PlayReloadSound()
    {
        if (reloadAudioSource == null || reloadSound == null) return;
        reloadAudioSource.PlayOneShot(reloadSound);
    }
    public void PlayReloadAnimation()
    {
        if (weaponAnimator != null)
            weaponAnimator.SetTrigger("Reload");
    }
    public IEnumerator PlayShotgunReload(int bulletsToReload)
    {
        if (shotgunInsertSound == null) yield break;

        float timePerBullet = shotgunInsertSound.length / 8f; // 11sec / 8 σφαιρες

        for (int i = 0; i < bulletsToReload; i++)
        {
            // Παιζει απο τη σωστη θεση του clip
            audioSource.clip = shotgunInsertSound;
            audioSource.time = i * timePerBullet;
            audioSource.Play();

            yield return new WaitForSeconds(timePerBullet);

            audioSource.Stop();
        }

        // Ηχος pump στο τελος
        if (shotgunEndSound != null)
            audioSource.PlayOneShot(shotgunEndSound);
    }
    public void StopReloadSound()
    {
        if (reloadAudioSource != null)
            reloadAudioSource.Stop();
        if (audioSource != null)
            audioSource.Stop();
    }

}
