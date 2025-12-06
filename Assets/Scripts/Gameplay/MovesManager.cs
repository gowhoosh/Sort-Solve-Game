using UnityEngine;
using TMPro;

public class MovesManager : MonoBehaviour
{
    public static MovesManager Instance;

    [Header("Settings")]
    public int movesLeft = 20; // Set your starting moves here
    public TMP_Text movesText;     // Drag your UI Text object here in the Inspector

    private void Awake()
    {
        // specific singleton setup
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        UpdateUI();
    }

    public void DecrementMove()
    {
        if (movesLeft > 0)
        {
            movesLeft--;
            UpdateUI();
        }

        if (movesLeft <= 0)
        {
            Debug.Log("Level Failed");
            LevelManager.Instance.HasFailed();
        }
    }

    private void UpdateUI()
    {
        if (movesText != null)
        {
            movesText.text = movesLeft.ToString();
        }
    }
}