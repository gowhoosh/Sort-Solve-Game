using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadLastPlayedLevel()
    {
        int levelId = PlayerPrefs.GetInt("UnlockedLevel", 1);

        string levelName = "Level" + levelId;

        ScreenFader.Instance.FadeAndLoad(levelName);
        
        Debug.Log($"Loading level: {levelName}");
    }
}