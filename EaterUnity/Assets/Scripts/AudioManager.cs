using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    
    [Header("Music Clips")]
    public AudioClip backgroundMusic;
    
    [Header("SFX Clips")]
    public AudioClip hurtSound;
    
    [Header("Settings")]
    public float musicVolume = 0.7f;
    public float sfxVolume = 0.8f;
    public bool muteMusic = false;
    public bool muteSFX = false;
    
    public static AudioManager Instance { get; private set; }
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudio();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void InitializeAudio()
    {
        // Setup music source
        if (musicSource == null)
        {
            GameObject musicGO = new GameObject("MusicSource");
            musicGO.transform.SetParent(transform);
            musicSource = musicGO.AddComponent<AudioSource>();
        }
        
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;
        
        // Setup SFX source
        if (sfxSource == null)
        {
            GameObject sfxGO = new GameObject("SFXSource");
            sfxGO.transform.SetParent(transform);
            sfxSource = sfxGO.AddComponent<AudioSource>();
        }
        
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;
    }
    
    public void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && musicSource != null && !muteMusic)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }
    
    public void StopBackgroundMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }
    
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null && !muteSFX)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    
    public void PlayHurtSound()
    {
        PlaySFX(hurtSound);
    }
    
    public void MuteMusic()
    {
        muteMusic = true;
        if (musicSource != null)
        {
            musicSource.mute = true;
        }
    }
    
    public void UnmuteMusic()
    {
        muteMusic = false;
        if (musicSource != null)
        {
            musicSource.mute = false;
        }
    }
    
    public void MuteSFX()
    {
        muteSFX = true;
        if (sfxSource != null)
        {
            sfxSource.mute = true;
        }
    }
    
    public void UnmuteSFX()
    {
        muteSFX = false;
        if (sfxSource != null)
        {
            sfxSource.mute = false;
        }
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }
}