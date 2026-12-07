using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Music Clips")]
    [SerializeField] private AudioClip explorationMusic;
    [SerializeField] private AudioClip combatMusic;
    [SerializeField] private AudioClip bossMusic;

    [Header("Boss Sounds")]
    [SerializeField] private AudioClip bossRoarSound;
    [SerializeField] private AudioClip bossEnragedRoarSound;
    [SerializeField] private AudioClip bossDeathSound;

    [Header("Settings")]
    [SerializeField] private float fadeSpeed = 1f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private bool isInCombat = false;
    private int enemiesAwareOfPlayer = 0;
    private Coroutine fadeCoroutine;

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

        // AudioSource για μουσικη
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = 0.5f;
        musicSource.spatialBlend = 0f;

        // AudioSource για sound effects (roar, death)
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.volume = 1f;
        sfxSource.spatialBlend = 0f;
    }

    void Start()
    {
        PlayExploration();
    }

    // ===== ENEMY MUSIC =====
    public void EnemySpottedPlayer()
    {
        enemiesAwareOfPlayer++;
        if (!isInCombat)
        {
            isInCombat = true;
            SwitchMusic(combatMusic);
        }
    }

    public void EnemyLostPlayer()
    {
        enemiesAwareOfPlayer--;
        if (enemiesAwareOfPlayer <= 0)
        {
            enemiesAwareOfPlayer = 0;
            isInCombat = false;
            SwitchMusic(explorationMusic);
        }
    }

    // ===== BOSS MUSIC & SOUNDS =====
    public void StartBossFight()
    {
        if (bossRoarSound != null)
            sfxSource.PlayOneShot(bossRoarSound);
        SwitchMusic(bossMusic);
    }

    public void PlayBossEnragedRoar()
    {
        if (bossEnragedRoarSound != null)
            sfxSource.PlayOneShot(bossEnragedRoarSound);
    }

    public void PlayBossDeathSound()
    {
        if (bossDeathSound != null)
            sfxSource.PlayOneShot(bossDeathSound);
    }

    public void StopBossFight()
    {
        SwitchMusic(explorationMusic);
    }

    // ===== HELPERS =====
    private void PlayExploration()
    {
        if (explorationMusic == null) return;
        musicSource.clip = explorationMusic;
        musicSource.Play();
    }

    private void SwitchMusic(AudioClip newClip)
    {
        if (newClip == null) return;
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeToNewMusic(newClip));
    }

    private IEnumerator FadeToNewMusic(AudioClip newClip)
    {
        while (musicSource.volume > 0f)
        {
            musicSource.volume -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        musicSource.clip = newClip;
        musicSource.Play();

        while (musicSource.volume < 0.5f)
        {
            musicSource.volume += Time.deltaTime * fadeSpeed;
            yield return null;
        }

        musicSource.volume = 0.5f;
    }
    public void ResetToExploration()
    {
        enemiesAwareOfPlayer = 0;
        isInCombat = false;
        SwitchMusic(explorationMusic);
    }
}