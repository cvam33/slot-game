using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Controls the guide character's reactions and messages
/// based on game events like wins, losses, and spins.
/// </summary>
public class GuideController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text guideText;
    [SerializeField] private GameObject speechBubble;
    [SerializeField] private SlotGameManager gameManager;

    [Header("Settings")]
    [SerializeField] private float messageDuration = 3f;

    // Messages for different events
    private string[] spinMessages = {
        "Good luck!",
        "Here we go!",
        "Fingers crossed!",
        "You got this!",
        "Let's win big!"
    };

    private string[] lossMessages = {
        "Try one more time, you'll win for sure!",
        "Don't give up, luck is coming!",
        "So close! Spin again!",
        "Keep going, big win is near!",
        "One more spin could change everything!"
    };

    private string[] winMessages = {
        "Amazing! You're on fire!",
        "Woohoo! You won!",
        "Incredible! Keep it up!",
        "Yes! You're a winner!",
        "Spectacular win!"
    };

    private string[] increaseBetMessages = {
        "Bold move! Higher bet, bigger win!",
        "I like your confidence!",
        "Big bets, big rewards!",
        "That's the spirit, go big!",
    };

    private string[] lowBalanceMessages = {
        "Careful, your balance is low!",
        "Maybe try a smaller bet?",
        "Don't worry, one spin could turn it around!",
    };

    private Coroutine messageCoroutine;

    private void Start()
    {
        // Register for game events
        if (gameManager != null)
        {
            gameManager.OnWin += HandleWin;
            gameManager.OnGameStateChanged += HandleGameStateChanged;
            gameManager.OnBalanceChanged += HandleBalanceChanged;
        }

        // Show welcome message
        ShowMessage("Hi! Welcome! Press SPIN to play! 🎰");
    }

    private void OnDestroy()
    {
        // Unregister events
        if (gameManager != null)
        {
            gameManager.OnWin -= HandleWin;
            gameManager.OnGameStateChanged -= HandleGameStateChanged;
            gameManager.OnBalanceChanged -= HandleBalanceChanged;
        }
    }

    /// <summary>
    /// Called when player wins.
    /// </summary>
    private void HandleWin(int winAmount)
    {
        string message = winMessages[Random.Range(0, winMessages.Length)];
        ShowMessage($"{message}\n+${winAmount}! 🎉");
    }

    /// <summary>
    /// Called when game state changes (spinning/stopped).
    /// </summary>
    private void HandleGameStateChanged(bool isSpinning)
    {
        if (isSpinning)
        {
            string message = spinMessages[Random.Range(0, spinMessages.Length)];
            ShowMessage(message);
        }
        else
        {
            // Show loss message if no win
            string message = lossMessages[Random.Range(0, lossMessages.Length)];
            ShowMessage(message);
        }
    }

    /// <summary>
    /// Called when balance changes.
    /// </summary>
    private void HandleBalanceChanged(int newBalance)
    {
        if (newBalance < 50)
        {
            string message = lowBalanceMessages[Random.Range(0, lowBalanceMessages.Length)];
            ShowMessage(message);
        }
    }

    /// <summary>
    /// Call this when player increases bet.
    /// </summary>
    public void OnBetIncreased()
    {
        string message = increaseBetMessages[Random.Range(0, increaseBetMessages.Length)];
        ShowMessage(message);
    }

    /// <summary>
    /// Shows a message in the speech bubble.
    /// </summary>
    public void ShowMessage(string message)
    {
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        messageCoroutine = StartCoroutine(DisplayMessage(message));
    }

    /// <summary>
    /// Displays message with fade effect.
    /// </summary>
    private IEnumerator DisplayMessage(string message)
    {
        if (guideText != null)
            guideText.text = message;

        if (speechBubble != null)
            speechBubble.SetActive(true);

        yield return new WaitForSeconds(messageDuration);

        if (speechBubble != null)
            speechBubble.SetActive(false);
    }
}