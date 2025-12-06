using UnityEngine;
using System.Collections;

public class TubeTapHandler : MonoBehaviour
{
    public static TubeTapHandler Instance;

    [Header("Dependencies")]
    private Tube selectedTube = null;
    public Ball selectedBall = null;
    private Vector3 originalBallPosition;
    
    [Header("Animation Settings")]
    public float hoverSpeed = 10f;
    public float moveSpeed = 5f;

    // Handle rapid taps by disabling input when ball is moving
    private bool isProcessingMove = false;

    private void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        // Prevents tube taps if any overlay panel is active
        bool overlayActive = false;

        if (SettingsMenu.Instance != null)
        {
            if (SettingsMenu.Instance.panelActive)
            {
                overlayActive = true;
            }
        }
        else 

        if (VictoryScreen.Instance != null || FailScreen.Instance != null)
        {
            overlayActive = true;
        } 
        else

        {
            overlayActive = false;
        }
        
        // Tapping on any part of the screen calls DetectTubeTap()
        // Does not call when any overlay is active
        // Does not call when a ball is still moving
        if (Input.GetMouseButtonDown(0) && !overlayActive && !isProcessingMove)
        {
            DetectTubeTap();
        }

        // Animation for selecting a ball (hover over tube)
        // Does not run when a ball is still moving
        if (selectedBall != null && selectedTube != null && !isProcessingMove)
        {
            selectedBall.transform.position = Vector3.Lerp(
                selectedBall.transform.position, 
                selectedTube.hoverPosition.position, 
                Time.deltaTime * hoverSpeed
            );
        }
    }

    // Detects if a tube was tapped
    void DetectTubeTap()
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        Tube tappedTube = null;
        if (hit != null)
        {
            tappedTube = hit.GetComponent<Tube>();
        }

        // Return ball to origin tube if the same tube was tapped
        if (tappedTube == null || tappedTube == selectedTube)
        {
            if (selectedBall != null)
            {
                ReturnBallToTube(selectedBall, selectedTube);
            }
            return; 
        }

        // If different tube was tapped, run HandleTubeTap
        HandleTubeTap(tappedTube);
    }

    void HandleTubeTap(Tube tube)
    {
        // Runs when user tries to pick up a ball from the tube
        if (selectedTube == null)
        {
            // Only starts picking a ball up if the tapped tube is not empty
            if (!tube.IsEmpty())
            {
                // Play pickup sound first to avoid delay
                if (AudioManager.Instance != null && AudioManager.Instance.ballPickUp != null)
                {
                    AudioManager.Instance.PlayBallPickUp();
                }

                selectedTube = tube;
                selectedBall = tube.RemoveBall(); // Removes picked up ball from the list of balls in the tube
                
                // Stores original position of picked up ball
                if (selectedTube.slots.Length > tube.balls.Count)
                {
                    originalBallPosition = selectedTube.slots[tube.balls.Count].position;
                }
                // Fallback to current position of ball if error
                else
                {
                    originalBallPosition = selectedBall.transform.position; 
                }
            }
        }
        // Runs when user is moving the ball to the same or a different tube
        else
        {
            TryMoveBall(selectedTube, tube);
        }
    }

    void TryMoveBall(Tube from, Tube to)
    {
        // Cancels if there is no selected ball or
        // player tapped the same tube twice
        if (selectedBall == null || from == to)
        {
            ResetSelection();
            return;
        }

        // Check if destination tube is valid,
        // deselects ball if false
        if (!to.CanDropHere())
        {
            ReturnBallToTube(selectedBall, from);
            return;
        }
        
        // For decrementing the Moves count
        // For MovesManager.cs
        if (MovesManager.Instance != null)
        {
            MovesManager.Instance.DecrementMove();
        }

        // Animate moving ball
        MoveBallAnimated(selectedBall, from, to);
    }

    // Return ball to same tube animation
    void ReturnBallToTube(Ball ball, Tube origin)
    {
        isProcessingMove = true; // To prevent input (taps) while ball is moving
        StartCoroutine(MoveRoutine(ball, origin, origin, origin.NextDropPosition, true));
    }

    // Move ball to different tube animation
    void MoveBallAnimated(Ball ball, Tube origin, Tube destination)
    {
        isProcessingMove = true; // To prevent input (taps) while ball is moving
        StartCoroutine(MoveRoutine(ball, origin, destination, destination.NextDropPosition, false));
    }

IEnumerator MoveRoutine(Ball ball, Tube fromTube, Tube targetTube, Vector3 endPosition, bool isReturn)
    {
        // Play sound first to lessen delay
        if (AudioManager.Instance?.ballDrop != null)
            AudioManager.Instance.PlayBallDrop();

        // Declare positions
        Vector3 startPos = ball.transform.position; // Starting position
        Vector3 startHover = fromTube.hoverPosition.position; // Hovering position
        Vector3 endHover = targetTube.hoverPosition.position; // Destination tube (topmost empty space)

        float t = 0;

        // Lift ball from tube
        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            ball.transform.position = Vector3.Lerp(startPos, startHover, t);
            yield return null;
        }

        // Move to different tube
        if (fromTube != targetTube)
        {
            t = 0;
            while (t < 1f)
            {
                t += Time.deltaTime * moveSpeed;
                ball.transform.position = Vector3.Lerp(startHover, endHover, t);
                yield return null;
            }
        }

        // Drop ball
        t = 0;
        // Check origin
        // Different tube = drop from endHover. Same tube = drop from startHover
        Vector3 dropStartPoint = (fromTube != targetTube) ? endHover : startHover;

        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed; 
            ball.transform.position = Vector3.Lerp(dropStartPoint, endPosition, t);
            yield return null;
        }

        // Snap ball to end position
        ball.transform.position = endPosition;
        // Add ball to destination tube list of balls
        targetTube.AddBall(ball); 

        // Cleanup
        ResetSelection();
        
        // Unlock input (taps)
        isProcessingMove = false;
    }

    
    private void ResetSelection()
    {
        selectedTube = null;
        selectedBall = null;
    }
}