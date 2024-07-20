using System.Collections;
using System.Collections.Generic;
using Packing.Gameplay;
using UnityEngine;

public class BallThrower : MonoBehaviour
{
   
    private GameObject Ball;
    private Rigidbody rb;

    // Swipe-related variables
    private Vector2 startPos; // Starting position of the swipe
    private Vector2 endPos;   // Ending position of the swipe
    private float swipeDistance; // Distance covered in the swipe
    public float MinSwipeDist = 0f; // Minimum swipe distance to count as a flick
    private float swipeTime; // Time taken for the swipe

    // Ball speed and velocity
    private float BallVelocity = 0f; // Current velocity of the ball
    private float BallSpeed = 0f;    // Speed of the ball
    public float MaxBallSpeed = 40f; // Maximum speed of the ball

    // Timing for swipe
    private float startTime; // Time when the swipe started
    private float endTime;   // Time when the swipe ended

    // Throw mechanics
    private Vector3 angle; // Angle at which the ball is thrown
    private bool thrown = false; // Indicates if the ball has been thrown
    private bool holding = false; // Indicates if the ball is being held

    // Smooth movement
    private Vector3 newPosition; // New position for smooth movement
    public float smooth = 0.7f; // Smoothness factor for movement

    

    private void ResetBall()
    {
        // Reset the ball's state and related variables
        angle = Vector3.zero;
        endPos = Vector2.zero;
        startPos = Vector2.zero;
        BallSpeed = 0f;
        startTime = 0f;
        endTime = 0f;
        swipeDistance = 0f;
        swipeTime = 0f;
        thrown = false;
        holding = false;

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.useGravity = false; // Disable gravity for the initial setup
        }
    }

    private void PickupBall()
    {
        // Check if the main camera is assigned
        if (Camera.main == null)
        {
            Debug.LogError("Main camera not found.");
            return;
        }

        // Get the current mouse position
        Vector3 mousePos = Input.mousePosition;

        // Calculate the depth (distance from the camera) based on the ball's world position
        float distanceFromCamera = Camera.main.WorldToScreenPoint(Ball.transform.position).z;

        // Set the Z coordinate of the mouse position to match the ball's depth
        mousePos.z = distanceFromCamera;

        // Convert the mouse position to world space
        Vector3 newPosition = Camera.main.ScreenToWorldPoint(mousePos);

        // Smoothly move the ball's position towards the new position
        Ball.transform.position = Vector3.Lerp(Ball.transform.position, newPosition, smooth * Time.deltaTime);
    }



    private void Update()
    {
        // Pick up the ball if currently holding it
        if (holding)
        {
            PickupBall();
        }

        // Return early if the ball has already been thrown
        if (thrown)
        {
            return;
        }

        // Handle input for picking up the ball
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100f))
            {
                if (hit.collider.TryGetComponent(out SelectableItem item))
                {
                    Ball = item.gameObject;
                    rb = item.rigidbody;
                    // Start holding the ball
                    startTime = Time.time;
                    startPos = Input.mousePosition;
                    holding = true;
                }
            }
        }

        // Handle input for throwing the ball
        if (Input.GetMouseButtonUp(0))
        {
            endTime = Time.time;
            endPos = Input.mousePosition;

            swipeDistance = (endPos - startPos).magnitude;
            swipeTime = endTime - startTime;

            // Throw the ball if swipe is fast and long enough
            if (swipeTime < 0.5f && swipeDistance > 30f)
            {
                // Calculate speed and angle
                CalSpeed();
                CalAngle();

                // Apply force to the ball based on calculated angle and speed
                rb.AddForce(new Vector3(angle.x * BallSpeed, angle.y * BallSpeed, angle.z * BallSpeed), ForceMode.VelocityChange);

                // Enable gravity and reset states
                rb.useGravity = true;
                holding = false;
                thrown = true;
            }
        }
    }

    private void CalAngle()
    {
        // Calculate the world position of the end point adjusted by a fixed offset
        Vector3 endWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(endPos.x, endPos.y, Camera.main.nearClipPlane + 5f));
    
        // Compute the direction vector from the ball to the end world position
        angle = endWorldPos - Ball.transform.position;
        angle.Normalize(); // Normalize to get direction
    }

    private void CalSpeed()
    {
        if (swipeTime > 0)
        {
            // Calculate BallVelocity based on swipe distance and time
            BallVelocity = swipeDistance / swipeTime;
        
            // Adjust BallSpeed based on BallVelocity
            BallSpeed = BallVelocity * 48f;

            // Cap BallSpeed at MaxBallSpeed
            if (BallSpeed > MaxBallSpeed)
            {
                BallSpeed = MaxBallSpeed;
            }
            else if (BallSpeed < MaxBallSpeed)
            {
                BallSpeed += 40f;
            }

            // Reset swipe time
            swipeTime = 0;
        }
    }
}
