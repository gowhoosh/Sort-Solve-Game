using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryScreen : MonoBehaviour
{
    public static VictoryScreen Instance;

    public GameObject panel;

    private void Awake()
    {
        Instance = this;
    }

    public void NextLevel()
    {   
        // Return to Main Menu if user reaches last level
        if (SceneManager.GetActiveScene().buildIndex == SceneManager.sceneCountInBuildSettings - 1)
        {
            ScreenFader.Instance.FadeAndLoad("Main Menu");
        }
        // Proceed to next level
        else
        {
            ScreenFader.Instance.FadeAndLoad(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}