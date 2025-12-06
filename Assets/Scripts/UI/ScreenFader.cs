using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;

    private CanvasGroup cg;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            cg = GetComponent<CanvasGroup>();
            Debug.Log("CanvasGroup found: " + cg);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void FadeAndLoad(string scene)
    {
        StartCoroutine(FadeRoutine(scene));
    }

    public void FadeAndLoad(int scene)
    {
        StartCoroutine(FadeRoutine(scene));
    }

    public float fadeSpeed = 2f;   // Higher = faster

    IEnumerator FadeRoutine(string sceneName)
    {
        // Fade to black
        while (cg.alpha < 1f)
        {
            cg.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }

        SceneManager.LoadScene(sceneName);

        // Fade back in
        while (cg.alpha > 0f)
        {
            cg.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }
    }

    IEnumerator FadeRoutine(int sceneNum)
    {
        // Fade to black
        while (cg.alpha < 1f)
        {
            cg.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }

        SceneManager.LoadScene(sceneNum);

        // Fade back in
        while (cg.alpha > 0f)
        {
            cg.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }
    }
}
