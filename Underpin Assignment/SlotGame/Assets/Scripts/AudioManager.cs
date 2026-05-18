using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages all audio in the slot machine game.
/// Handles sound effects, music, and volume control.
/// </summary>
public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    
    [Header("Audio Source References")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    
    [Header("Audio Clips")]
    [SerializeField] private AudioClip spinStartClip;
    [SerializeField] private AudioClip spinEndClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip lossClip;
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip jackpotClip;
    
    [Header("Volume Settings")]
    [SerializeField] private float musicVolume = 0.7f;
    [SerializeField] private float sfxVolume = 1f;
    [SerializeField] private bool muted = false;

    private Dictionary<string, AudioClip> clipDictionary = new Dictionary<string, AudioClip>();
    private float originalMusicVolume;
    private float originalSFXVolume;

    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<AudioManager>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("AudioManager");
                    instance = obj.AddComponent<AudioManager>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        // Singleton pattern
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        
        // Create audio sources if they don't exist
        if (musicSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.SetParent(transform);
            musicSource = musicObj.AddComponent<AudioSource>();
        }

        if (sfxSource == null)
        {
            GameObject sfxObj = new GameObject("SFXSource");
            sfxObj.transform.SetParent(transform);
            sfxSource = sfxObj.AddComponent<AudioSource>();
        }

        InitializeAudio();
    }

    /// <summary>
    /// Initializes audio settings and populates clip dictionary.
    /// </summary>
    private void InitializeAudio()
    {
        // Set up audio sources
        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;
        
        originalMusicVolume = musicVolume;
        originalSFXVolume = sfxVolume;

        // Populate clip dictionary
        if (spinStartClip != null)
            clipDictionary["spin_start"] = spinStartClip;
        if (spinEndClip != null)
            clipDictionary["spin_end"] = spinEndClip;
        if (winClip != null)
            clipDictionary["win"] = winClip;
        if (lossClip != null)
            clipDictionary["loss"] = lossClip;
        if (buttonClickClip != null)
            clipDictionary["button_click"] = buttonClickClip;
        if (jackpotClip != null)
            clipDictionary["jackpot"] = jackpotClip;

        // Start background music
        if (backgroundMusic != null)
        {
            PlayMusic(backgroundMusic, true);
        }

        Debug.Log("[Audio] AudioManager initialized with " + clipDictionary.Count + " clips");
    }

    /// <summary>
    /// Plays a sound effect.
    /// </summary>
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (muted || clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
    }

    /// <summary>
    /// Plays a sound effect by name (from dictionary).
    /// </summary>
    public void PlaySFXByName(string name, float volumeScale = 1f)
    {
        if (clipDictionary.ContainsKey(name))
        {
            PlaySFX(clipDictionary[name], volumeScale);
        }
        else
        {
            Debug.LogWarning($"[Audio] Sound effect '{name}' not found in dictionary");
        }
    }

    /// <summary>
    /// Plays background music.
    /// </summary>
    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (muted || clip == null || musicSource == null)
            return;

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    /// <summary>
    /// Stops the background music.
    /// </summary>
    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    /// <summary>
    /// Pauses the background music.
    /// </summary>
    public void PauseMusic()
    {
        if (musicSource != null)
            musicSource.Pause();
    }

    /// <summary>
    /// Resumes the background music.
    /// </summary>
    public void ResumeMusic()
    {
        if (musicSource != null)
            musicSource.UnPause();
    }

    /// <summary>
    /// Sets the music volume (0-1).
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
            musicSource.volume = musicVolume;
    }

    /// <summary>
    /// Sets the SFX volume (0-1).
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
    }

    /// <summary>
    /// Toggles mute state.
    /// </summary>
    public void ToggleMute()
    {
        muted = !muted;
        UpdateMuteState();
    }

    /// <summary>
    /// Sets mute state directly.
    /// </summary>
    public void SetMute(bool shouldMute)
    {
        muted = shouldMute;
        UpdateMuteState();
    }

    /// <summary>
    /// Updates the mute state for all audio sources.
    /// </summary>
    private void UpdateMuteState()
    {
        if (muted)
        {
            musicSource.volume = 0;
            sfxSource.volume = 0;
        }
        else
        {
            musicSource.volume = musicVolume;
            sfxSource.volume = sfxVolume;
        }
    }

    /// <summary>
    /// Gets the current mute state.
    /// </summary>
    public bool IsMuted()
    {
        return muted;
    }

    /// <summary>
    /// Plays the spin start sound.
    /// </summary>
    public void PlaySpinStart()
    {
        PlaySFXByName("spin_start");
    }

    /// <summary>
    /// Plays the spin end sound.
    /// </summary>
    public void PlaySpinEnd()
    {
        PlaySFXByName("spin_end");
    }

    public void StopSpinSound()
    {
        sfxSource.Stop();
    }

    /// <summary>
    /// Plays the win sound.
    /// </summary>

    public void PlayWin()
    {
        PlaySFXByName("win", 1.2f); // Slightly louder for emphasis
    }

    /// <summary>
    /// Plays the jackpot sound (for major wins).
    /// </summary>
    public void PlayJackpot()
    {
        PlaySFXByName("jackpot", 1.5f);
    }

    /// <summary>
    /// Plays the loss sound.
    /// </summary>
    public void PlayLoss()
    {
        PlaySFXByName("loss");
    }

    /// <summary>
    /// Plays a button click sound.
    /// </summary>
    public void PlayButtonClick()
    {
        PlaySFXByName("button_click", 0.8f);
    }
}
