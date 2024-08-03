using System.Collections;
using Packing.Tutorial;
using Packing.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    [SerializeField] private TutorialController _tutorialController;
    public float timeRemaining = 60f; // Total time for the level in seconds
    public TextMeshProUGUI timerText; // Reference to the UI Text to display the timer
   // public GameObject levelFailPanel; // Reference to the Level Fail panel
    private bool isTimerRunning = false;

    private void Start()
    {
        //levelFailPanel.SetActive(false); // Ensure level fail panel is hidden at start
        UpdateTimerText();
    }

    public void StartTime(int time)
    {
        timeRemaining = time;
        UpdateTimerText();
        isTimerRunning = true;
    }

    private void Update()
    {
        if (GameStates.gameStates != State.Play) return;
        var isTutorialRunning = _tutorialController.IsIntroTutorial || _tutorialController.IsMagnetTutorial ||
                                _tutorialController.IsRobotTutorial || _tutorialController.IsTimerTutorial;
        if (isTimerRunning && !isTutorialRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerText();
            }
            else
            {
                TimerCompleted();
            }
        }
    }

    // Start the timer
    public void StartTimer()
    {
        isTimerRunning = true;
    }

    // Stop the timer
    public void StopTimer()
    {
        isTimerRunning = false;
    }

    // Resume the timer
    public void ResumeTimer()
    {
        isTimerRunning = true;
    }

    // Add extra time to the timer
    public void AddTime(float extraTime)
    {
        timeRemaining += extraTime;
        UpdateTimerText();
        GameStates.gameStates = State.Play;
        ResumeTimer();
    }

    // Update the timer text
    private void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Handle timer completion
    private void TimerCompleted()
    {
        isTimerRunning = false;
        GameStates.gameStates = State.Pause;
        timerText.text = string.Format("{0:00}:{1:00}", 0, 0);
        UIController.Instance.GameFail();
        // levelFailPanel.SetActive(true); // Show level fail panel
        // Add any additional logic for level fail here
    }
   
}