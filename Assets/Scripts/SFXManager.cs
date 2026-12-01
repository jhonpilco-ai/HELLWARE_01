using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("Audio Source")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Player")]
    public AudioClip playerStep;
    public AudioClip playerDefeat;

    [Header("Objects")]
    public AudioClip pushStone;
    public AudioClip keyPickup;

    [Header("Enemies")]
    public AudioClip enemyHit;
    public AudioClip enemyDeath;

    [Header("Environment")]
    public AudioClip trapActivate;
    public AudioClip doorOpen;

    [Header("UI")]
    public AudioClip uiResult;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayPlayerStep()
    {
        PlaySound(playerStep);
    }

    public void PlayPlayerDefeat()
    {
        PlaySound(playerDefeat);
    }

    public void PlayPushStone()
    {
        PlaySound(pushStone);
    }

    public void PlayKeyPickup()
    {
        PlaySound(keyPickup);
    }

    public void PlayEnemyHit()
    {
        PlaySound(enemyHit);
    }

    public void PlayEnemyDeath()
    {
        PlaySound(enemyDeath);
    }

    public void PlayTrapActivate()
    {
        PlaySound(trapActivate);
    }

    public void PlayDoorOpen()
    {
        PlaySound(doorOpen);
    }

    public void PlayUIResult()
    {
        PlaySound(uiResult);
    }

    [ContextMenu("Probar sonido de llave")]
    private void TestKeySound()
    {
        PlayKeyPickup();
    }
}