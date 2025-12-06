using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelNumberDisplay : MonoBehaviour
{
    public Image levelImage;

    void Start()
    {
        int levelIndex = SceneManager.GetActiveScene().buildIndex - 1;

        Sprite levelSprite = Resources.Load<Sprite>("LevelDisplay/Level" + levelIndex);

        if (levelSprite != null)
            levelImage.sprite = levelSprite;
        else
            Debug.LogWarning("Missing sprite for Level " + levelIndex);
    }
}
