using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float transitionTime = 1f;

    public void PlayGame()
    {
        Debug.Log("PlayGame clicked");
        StartCoroutine(AnimateOutAndPlay());
    }

    public void LevelSelect()
    {
        ScreenFader.Instance.FadeAndLoad("Level Select");
    }

    private IEnumerator AnimateOutAndPlay()
    {
        if (animator != null)
            animator.SetTrigger("Hide");

        yield return new WaitForSeconds(transitionTime);

        GameManager gameManager = FindObjectOfType<GameManager>();

        if (gameManager != null)
        {
            gameManager.LoadLastPlayedLevel();
        }
        else
        {
            Debug.LogWarning("GameManager not found in scene!");
        }
    }
}