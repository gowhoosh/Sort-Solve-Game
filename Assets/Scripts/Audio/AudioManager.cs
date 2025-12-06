using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    // AudioSource components to be used
    public AudioSource musicSource;
    public AudioSource sfxSource;

    // Mute settings that can be changed in the settings panel
    public bool musicMuted = false;
    public bool sfxMuted = false;

    // SFX files to play during gameplay
    public AudioClip victory;
    public AudioClip failed;
    public AudioClip ballPickUp;
    public AudioClip ballDrop;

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
        }
    }

    // For any SFX. Must have arguments where this function is used
    public void PlaySFX(AudioClip clip)
    {
        if (!sfxMuted)
            sfxSource.PlayOneShot(clip);
    }

    // Victory music, plays when user wins a level
    // Treated as SFX
    // Used in Gameplay > LevelManager.cs
    public void PlayVictoryMusic()
    {
        if (!sfxMuted)
            sfxSource.PlayOneShot(victory);
    }
    
    // Fail music, plays when user runs out of moves
    // Treated as SFX
    // Used in Gameplay > LevelManager.cs
    public void PlayFailedMusic()
    {
        if (!sfxMuted)
            sfxSource.PlayOneShot(failed);
    }

    // Ball pickup SFX
    // Used in Gameplay > TubeTapHandler.cs
    public void PlayBallPickUp()
    {
        if (!sfxMuted)
            sfxSource.PlayOneShot(ballPickUp);
    }

    // Ball drop SFX
    // Used in Gameplay > TubeTapHandler.cs
    public void PlayBallDrop()
    {
        if (!sfxMuted)
            sfxSource.PlayOneShot(ballDrop);
    }

    // Music mute toggle
    // Used in UI > SettingsMenu.cs
    public void ToggleMusic()
    {
        musicMuted = !musicMuted;
        musicSource.mute = musicMuted;
    }

    // SFX mute toggle
    // Used in UI > SettingsMenu.cs
    public void ToggleSFX()
    {
        sfxMuted = !sfxMuted;
        sfxSource.mute = sfxMuted;
    }
}