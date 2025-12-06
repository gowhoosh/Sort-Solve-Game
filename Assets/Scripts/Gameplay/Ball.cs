using UnityEngine;
using TMPro;

public class Ball : MonoBehaviour
{
    public enum BallType
    {
        Number,
        Obstacle
    }

    public BallType ballType; // Set ball type in inspector, either number or obstacle
    public int value;
    public TextMeshPro valueText;
    
    [Header("Sprite Settings")]
    public SpriteRenderer spriteRenderer;
    public Sprite numberSprite; // Sprite for number balls
    public Sprite obstacleSprite; // Sprite for obstacle balls

    private void Start()
    {
        // Get the SpriteRenderer if it hasn't been set in the Inspector
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        if (ballType == BallType.Number)
        {
            // Set text for Number type
            valueText.text = value.ToString();
            valueText.enabled = true;
            
            // Set sprite for Number type
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = numberSprite;
            }
        }
        else // BallType.Obstacle
        {
            // Hide text for Obstacle type
            valueText.text = "";
            valueText.enabled = false;
            
            // Set sprite for Obstacle type
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = obstacleSprite;
            }
        }
    }
}