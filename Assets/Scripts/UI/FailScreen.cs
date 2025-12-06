using UnityEngine;
using UnityEngine.SceneManagement;

public class FailScreen : MonoBehaviour
{
    public static FailScreen Instance;

    public GameObject panel;

    private void Awake()
{
    Instance = this;
}

    public void Retry()
    {
        ScreenFader.Instance.FadeAndLoad(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackHome()
    {
        ScreenFader.Instance.FadeAndLoad("Main Menu");
    }
}