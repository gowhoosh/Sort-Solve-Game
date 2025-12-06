using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public Tube[] tubes; // Used for checking if level is solved
    public GameObject victoryScreen;
    public GameObject failScreen;
    
    private bool hasWon = false; 

    private void Awake()
    {
        Instance = this;
    }

    // Checks for win on every frame, return if user has won
    private void Update()
    {
        if (hasWon)
        {
            return;
        }

        // Prevents checking while a ball is selected by the user
        if (TubeTapHandler.Instance != null && TubeTapHandler.Instance.selectedBall == null)
        {
            CheckForWin();
        }
    }

    // Show fail screen when moves reach 0
    // Used in MovesManager.cs
    public void HasFailed()
    {
        StartCoroutine(FailedLevel());
    }

    // Checks each tube if IsTubeSolved() is true. If false, return
    // IsTubeSolved() function is from Tube.cs
    public void CheckForWin()
    {
        foreach (var t in tubes)
        {
            if (!t.IsTubeSolved())
                return;
        }

        // Runs when all IsTubeSolved() returns true
        hasWon = true;

        StartCoroutine(NextLevel());
    }

    IEnumerator FailedLevel()
    {   
        // Delayed to prevent simultaneous firing if last ball is a winning ball
        yield return new WaitForSeconds(1f);
        if (!hasWon)
        {
            failScreen.SetActive(true);
            if (AudioManager.Instance.failed != null) {
                if (AudioManager.Instance != null) {
                    AudioManager.Instance.PlayFailedMusic();
                }
            }
        }
    }

    IEnumerator NextLevel()
    {
        victoryScreen.SetActive(true);
        if (AudioManager.Instance.victory != null) {
            if (AudioManager.Instance != null) {
                AudioManager.Instance.PlayVictoryMusic();
            }
        }
        // Delayed to let animation play
        yield return new WaitForSeconds(2f);
        if (VictoryScreen.Instance != null) {
            VictoryScreen.Instance.NextLevel();
        }
        UnlockNewLevel();
    }

    void UnlockNewLevel()
    {   
        // Prevents unlocking of a non-existent level if user has reached the last level
        if (SceneManager.GetActiveScene().buildIndex == SceneManager.sceneCountInBuildSettings - 1)
        {
            return;
        }
        // Unlocks the next level to allow access to it from the Level Select scene
        if (SceneManager.GetActiveScene().buildIndex >= PlayerPrefs.GetInt("ReachedIndex"))
        {
            PlayerPrefs.SetInt("ReachedIndex", SceneManager.GetActiveScene().buildIndex + 1);
            PlayerPrefs.SetInt("UnlockedLevel", PlayerPrefs.GetInt("UnlockedLevel", 1) + 1);
            PlayerPrefs.Save();
        }
    }
}