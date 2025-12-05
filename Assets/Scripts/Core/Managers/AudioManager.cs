using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioSource loopingSfxAudioSource;

    [Header("Audio Clip Libraries")]
    [SerializeField] public Sound[] musicTracks;
    [SerializeField] public Sound[] sfxClips;

    private Dictionary<string, AudioClip> musicDictionary;
    private Dictionary<string, AudioClip> sfxDictionary;
    private void OnEnable()
    {
        GameEvents.OnGameHome += PlayMusic;
        GameEvents.OnGameRestart += PlayMusic;
    }

    private void OnDisable()
    {
        GameEvents.OnGameHome -= PlayMusic;
        GameEvents.OnGameRestart -= PlayMusic;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        musicDictionary = new Dictionary<string, AudioClip>();
        foreach (Sound sound in musicTracks)
        {
            musicDictionary.Add(sound.name, sound.clip);
        }

        sfxDictionary = new Dictionary<string, AudioClip>();
        foreach (Sound sound in sfxClips)
        {
            sfxDictionary.Add(sound.name, sound.clip);
        }
    }

    private void Start()
    {
        PlayMusic();
    }

    public void PlayMusic()
    {
        if (musicDictionary.TryGetValue("MainMusic", out AudioClip clip))
        {
            musicAudioSource.clip = clip;
            musicAudioSource.loop = true;
            musicAudioSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioManager: Music track not found: MainMusic");
        }
    }

    public void PlaySFX(string name)
    {
        if (sfxDictionary.TryGetValue(name, out AudioClip clip))
        {
            sfxAudioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning("AudioManager: SFX clip not found: " + name);
        }
    }

    public void PlayLoopingSFX(string name)
    {
        if (sfxDictionary.TryGetValue(name, out AudioClip clip))
        {
            if (loopingSfxAudioSource.clip != clip || !loopingSfxAudioSource.isPlaying)
            {
                loopingSfxAudioSource.clip = clip;
                loopingSfxAudioSource.loop = true;
                loopingSfxAudioSource.Play();
            }
        }
        else
        {
            Debug.LogWarning("AudioManager: SFX clip not found for looping: " + name);
        }
    }

    public void StopLoopingSFX()
    {
        loopingSfxAudioSource.Stop();
        loopingSfxAudioSource.clip = null;
    }

    public void PauseMusic()
    {
        musicAudioSource.Pause();
    }

    public void PauseSFX()
    {
        sfxAudioSource.Pause();
        loopingSfxAudioSource.Pause();
    }

    public void ContinueMusic()
    {
        musicAudioSource.UnPause();
    }

    public void ContinueSFX()
    {
        sfxAudioSource.UnPause();
        loopingSfxAudioSource.UnPause();
    }

    public void TurnDownAllSFX(float volume)
    {
        sfxAudioSource.volume = volume;
        loopingSfxAudioSource.volume = volume;
    }

    public void TurnDownAllMusic(float volume)
    {
        musicAudioSource.volume = volume;
    }

    public void StopMusic()
    {
        musicAudioSource.Stop();
        musicAudioSource.clip = null;
    }

    public bool IsSFXPlaying(string clipName)
    {
        if (sfxAudioSource.isPlaying && sfxAudioSource.clip != null && sfxAudioSource.clip.name == clipName)
            return true;

        if (loopingSfxAudioSource.isPlaying && loopingSfxAudioSource.clip != null && loopingSfxAudioSource.clip.name == clipName)
            return true;

        return false;
    }
}
