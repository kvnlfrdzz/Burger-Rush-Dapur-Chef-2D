using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Clips")]
    public AudioClip sfxSizzle;
    public AudioClip sfxPlop;
    public AudioClip sfxDing;
    public AudioClip sfxCoin;
    public AudioClip sfxBuzz;
    public AudioClip sfxWin;
    public AudioClip bgmCafe;

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource sizzleSource;
    public AudioSource bgmSource;

    [Header("Settings")]
    public float bgmVolume = 0.55f;
    public float sfxVolume = 0.85f;
    public bool isMuted = false;

    private void Awake()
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

        AudioListener.volume = 1f;

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;
        }

        if (sizzleSource == null)
        {
            sizzleSource = gameObject.AddComponent<AudioSource>();
            sizzleSource.loop = true;
            sizzleSource.volume = sfxVolume * 0.6f;
            sizzleSource.playOnAwake = false;
        }

        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.volume = bgmVolume;
            bgmSource.playOnAwake = false;
        }

        Debug.Log("[SoundManager] Audio sources initialized. AudioListener volume: " + AudioListener.volume);
    }

    private void Start()
    {
        PlayBGM();
    }

    public void PlayBGM()
    {
        if (bgmCafe != null && bgmSource != null)
        {
            bgmSource.clip = bgmCafe;
            bgmSource.volume = bgmVolume;
            bgmSource.Play();
            Debug.Log("[SoundManager] BGM playing: " + bgmCafe.name);
        }
        else
        {
            Debug.LogWarning("[SoundManager] BGM Clip is missing or AudioSource is null!");
        }
    }

    public void PlayPlop()
    {
        if (!isMuted && sfxPlop != null && sfxSource != null)
            sfxSource.PlayOneShot(sfxPlop, sfxVolume);
    }

    public void PlayDing()
    {
        if (!isMuted && sfxDing != null && sfxSource != null)
            sfxSource.PlayOneShot(sfxDing, sfxVolume);
    }

    public void PlayCoin()
    {
        if (!isMuted && sfxCoin != null && sfxSource != null)
            sfxSource.PlayOneShot(sfxCoin, sfxVolume);
    }

    public void PlayBuzz()
    {
        if (!isMuted && sfxBuzz != null && sfxSource != null)
            sfxSource.PlayOneShot(sfxBuzz, sfxVolume);
    }

    public void PlayWin()
    {
        if (!isMuted && sfxWin != null && sfxSource != null)
            sfxSource.PlayOneShot(sfxWin, sfxVolume);
    }

    public void StartSizzle()
    {
        if (!isMuted && sfxSizzle != null && sizzleSource != null && !sizzleSource.isPlaying)
        {
            sizzleSource.clip = sfxSizzle;
            sizzleSource.volume = sfxVolume * 0.6f;
            sizzleSource.Play();
        }
    }

    public void StopSizzle()
    {
        if (sizzleSource != null && sizzleSource.isPlaying)
        {
            sizzleSource.Stop();
        }
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        AudioListener.volume = isMuted ? 0f : 1f;
        Debug.Log("[SoundManager] Mute toggled: " + isMuted);
    }
}
