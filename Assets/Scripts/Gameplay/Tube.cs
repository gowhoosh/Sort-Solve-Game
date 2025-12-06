using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class Tube : MonoBehaviour
{
    [Header("Ball Settings")]
    public Transform[] slots; // Positions for each slot in a tube
    public List<Ball> balls = new List<Ball>(); // List of balls currently in the tube
    public Transform hoverPosition; // Position to hover the ball over the tube when selected

    [Header("Tube Target")]
    public int targetValue; // Target value of the tube to be achieved by the user
    public TextMeshPro targetText; // Display target value on screen

    public Vector3 NextDropPosition
    {
        get
        {
            if (IsFull()) return Vector3.zero; // Does not move ball when destination tube is full
            return slots[balls.Count].position; // Transfers the ball to next empty slot of destination tube
        }
    }

    private void Start()
    {
        // Grabs the target value set in inspector and displays it above the tube
        if (targetText != null) targetText.text = targetValue.ToString();
        PositionBalls(); // Reposition balls
    }

    public bool IsFull()
    {
        // Full when balls equal the number of slots in the tube
        return balls.Count >= slots.Length;
    }

    public bool IsEmpty()
    {
        // Empty when no balls are in the tube
        return balls.Count == 0;
    }

    public bool CanDropHere()
    {
        // Only allows dropping in tube when it is not full
        return !IsFull();
    }

    public void AddBall(Ball b)
    {
        balls.Add(b); // Add a ball to the list of balls
        PositionBalls(); // Reposition balls
    }

    public Ball RemoveBall()
    {
        // Does nothing if tube is empty
        if (balls.Count == 0)
            return null;

        // Removes ball from the list of balls, function returns the removed ball
        Ball b = balls[balls.Count - 1];
        balls.RemoveAt(balls.Count - 1);
        return b;
    }

    public void PositionBalls()
    {
        // Position balls based on their assigned slots in the tube's list of balls
        for (int i = 0; i < balls.Count; i++)
        {
            balls[i].transform.position = slots[i].position;
        }
    }

    public bool IsTubeSolved()
    {
        int sum = 0; // Default

        // Gets the sum of each ball in the tube
        foreach (var b in balls)
        {
            if (b.ballType == Ball.BallType.Number)
                sum += b.value;
        }

        // Returns true if sum equals tube's target value. Otherwise, false
        return sum == targetValue;
    }
}