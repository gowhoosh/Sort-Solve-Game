using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public static SettingsMenu Instance;
    public GameObject panel; // Refers to Settings Panel, allows Show() and Hide() functions

    [Header("UI Icons")]
    public Image musicButtonImage;
    public Image sfxButtonImage;

    [Header("Sprites")]
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;

    public Sprite sfxOnSprite;
    public Sprite sfxOffSprite;

    public bool panelActive = false;

    private void Awake()
    {
        Instance = this;
    }

    public void ToggleMusic()
    {
        AudioManager.Instance.ToggleMusic();

        // Update button image
        bool isMuted = AudioManager.Instance.musicMuted;
        musicButtonImage.sprite = isMuted ? musicOffSprite : musicOnSprite;
    }

    public void ToggleSFX()
    {
        AudioManager.Instance.ToggleSFX();

        // Update button image
        bool isMuted = AudioManager.Instance.sfxMuted;
        sfxButtonImage.sprite = isMuted ? sfxOffSprite : sfxOnSprite;
    }

    public void BackHome() => ScreenFader.Instance.FadeAndLoad("Main Menu");

    public void Show()
    {
        panel.SetActive(true);
        panelActive = true;
    }
    public void Hide() 
    {
        panel.SetActive(false);
        panelActive = false;
    }
}
