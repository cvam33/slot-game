using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Main game controller for the slot machine.
/// Manages game state, reel coordination, win detection, and payouts.
/// </summary>
public class SlotGameManager : MonoBehaviour
{
    [Header("Reels")]
    [SerializeField] private List<ReelController> reels = new List<ReelController>();
    
    [Header("Betting & Payouts")]
    [SerializeField] private int betAmount = 10;
    [SerializeField] private Dictionary<int, int> payoutTable = new Dictionary<int, int>(); // Symbol index -> payout multiplier
    
    [Header("Game State")]
    [SerializeField] private int playerBalance = 1000;
    [SerializeField] private int currentBet = 10;
    
    [Header("UI References")]
    [SerializeField] private TMP_Text balanceDisplay;
    [SerializeField] private TMP_Text betDisplay;
    [SerializeField] private TMP_Text winDisplay;
    [SerializeField] private TMP_Text messageDisplay;
    [SerializeField] private Button spinButton;

    [Header("Win Popup")]
    [SerializeField] private GameObject winPopup;
    [SerializeField] private TMP_Text winText;

    [Header("Animations")]
    [SerializeField] private Animator handleAnimator;

    private bool isGameActive = false;
    private int lastWinAmount = 0;
    private int lastWinSymbolIndex = -1;
    private bool canSpin = true;

    // Events
    public System.Action<bool> OnGameStateChanged;
    public System.Action<int> OnBalanceChanged;
    public System.Action<int> OnWin;

    private void Awake()
    {
        // Initialize payout table (can be adjusted)
        InitializePayoutTable();
        
        // Register callbacks for all reels
        foreach (ReelController reel in reels)
        {
            reel.OnReelStopped += OnReelStopped;
        }
    }

    private void Start()
    {
        UpdateUI();
        isGameActive = true;
    }

    /// <summary>
    /// Initializes the payout multipliers for each symbol.
    /// Customize this based on your game design.
    /// </summary>
    private void InitializePayoutTable()
    {
        // Example: Symbol 0 = 2x, Symbol 1 = 3x, Symbol 2 = 5x, etc.
        payoutTable[0] = 2;   // Cherry = 2x
        payoutTable[1] = 3;   // Bell = 3x
        payoutTable[2] = 5;   // Seven = 5x
        payoutTable[3] = 10;  // Wild/Jackpot = 10x
    }

    /// <summary>
    /// Initiates a spin if the player has enough balance and no spin is in progress.
    /// </summary>
    public void OnSpinButtonPressed()
    {
        if (!canSpin || !isGameActive)
        {
            Debug.Log("Cannot spin: Game is not active or spin is in progress.");
            return;
        }

        // Deduct bet from balance
        if (playerBalance < currentBet)
        {
            ShowMessage("Insufficient balance!");
            return;
        }

        playerBalance -= currentBet;
        lastWinAmount = 0;
        lastWinSymbolIndex = -1;
        UpdateUI();
        
        canSpin = false;
        ShowMessage("Spinning...");

        // Start spinning all reels
        StartAllReels();
    }

    /// <summary>
    /// Starts spinning on all reels with staggered timing for visual appeal.
    /// </summary>
    private void StartAllReels()
    {
        if (handleAnimator != null)
            handleAnimator.SetTrigger("Pull");
        AudioManager.Instance.PlaySpinStart();
        OnGameStateChanged?.Invoke(true);
        // Start each reel with a slight delay
        for (int i = 0; i < reels.Count; i++)
        {
            StartCoroutine(StartReelWithDelay(reels[i], i * 0.15f));
        }
    }

    /// <summary>
    /// Helper coroutine to stagger reel spin start times.
    /// </summary>
    private IEnumerator StartReelWithDelay(ReelController reel, float delay)
    {
        yield return new WaitForSeconds(delay);
        reel.StartSpin();
    }

    /// <summary>
    /// Called when a reel stops spinning.
    /// Checks if all reels have stopped and evaluates win condition.
    /// </summary>
    private void OnReelStopped(int symbolIndex)
    {
        // Check if all reels have stopped
        bool allReelsStopped = true;
        foreach (ReelController reel in reels)
        {
            if (reel.IsSpinning())
            {
                allReelsStopped = false;
                break;
            }
        }

        // If all reels stopped, check for win
        if (allReelsStopped)
        {
            StartCoroutine(CheckWinAndPayout());
        }
    }

    /// <summary>
    /// Checks if the player won and applies payout.
    /// Win condition: All reels show the same symbol.
    /// </summary>
    private IEnumerator CheckWinAndPayout()
    {
        // Small delay for visual effect
        yield return new WaitForSeconds(0.5f);
        AudioManager.Instance.StopSpinSound();

        // Get all current symbols
        int firstReelSymbol = reels[0].GetCurrentSymbolIndex();
        bool isWin = true;

        for (int i = 1; i < reels.Count; i++)
        {
            if (reels[i].GetCurrentSymbolIndex() != firstReelSymbol)
            {
                isWin = false;
                break;
            }
        }

        // Process win
        if (isWin)
        {
            lastWinSymbolIndex = firstReelSymbol;
            int multiplier = payoutTable.ContainsKey(firstReelSymbol) ? payoutTable[firstReelSymbol] : 1;
            lastWinAmount = currentBet * multiplier;
            playerBalance += lastWinAmount;

            ShowMessage($"WIN! +{lastWinAmount}");
            OnWin?.Invoke(lastWinAmount);
            AudioManager.Instance.PlayWin();

            // Play win animation/sound here
            PlayWinEffect();
        }
        else
        {
            AudioManager.Instance.PlayLoss();
            ShowMessage("No Match - Try Again!");
        }

        UpdateUI();
        canSpin = true;
        OnGameStateChanged?.Invoke(false);
    }

    /// <summary>
    /// Plays win effects (visual feedback, sounds, etc.).
    /// Can be extended with particle effects, sounds, etc.
    /// </summary>
    private void PlayWinEffect()
    {
        if (winPopup != null)
        {
            winPopup.SetActive(true);
            if (winText != null)
                winText.text = $"YOU WIN!\n+${lastWinAmount}";
            StartCoroutine(HideWinPopup());
        }
    }

    private IEnumerator HideWinPopup()
    {
        yield return new WaitForSeconds(2.5f);
        if (winPopup != null)
            winPopup.SetActive(false);
    }

    /// <summary>
    /// Increases the bet amount.
    /// </summary>
    public void IncreaseBet()
    {
        currentBet += 5;
        if (currentBet > playerBalance)
            currentBet = playerBalance;
        UpdateUI();
    }

    /// <summary>
    /// Decreases the bet amount.
    /// </summary>
    public void DecreaseBet()
    {
        currentBet = Mathf.Max(1, currentBet - 5);
        UpdateUI();
    }

    /// <summary>
    /// Sets the bet to a specific amount.
    /// </summary>
    public void SetBet(int amount)
    {
        if (amount > 0 && amount <= playerBalance)
        {
            currentBet = amount;
            UpdateUI();
        }
    }

    /// <summary>
    /// Resets the game and restores starting balance.
    /// </summary>
    public void ResetGame()
    {
        playerBalance = 1000;
        currentBet = 10;
        lastWinAmount = 0;
        lastWinSymbolIndex = -1;
        canSpin = true;
        UpdateUI();
        ShowMessage("Game Reset!");
    }

    /// <summary>
    /// Updates all UI elements.
    /// </summary>
    private void UpdateUI()
    {
        if (balanceDisplay != null)
            balanceDisplay.text = $"Balance: ${playerBalance}";
        
        if (betDisplay != null)
            betDisplay.text = $"Bet: ${currentBet}";
        
        if (winDisplay != null)
            winDisplay.text = $"Last Win: ${lastWinAmount}";

        OnBalanceChanged?.Invoke(playerBalance);
    }

    /// <summary>
    /// Displays a message on the UI.
    /// </summary>
    private void ShowMessage(string message)
    {
        if (messageDisplay != null)
            messageDisplay.text = message;
        
        Debug.Log($"[Game Message] {message}");
    }

    /// <summary>
    /// Gets the current player balance.
    /// </summary>
    public int GetBalance()
    {
        return playerBalance;
    }

    /// <summary>
    /// Gets the current bet amount.
    /// </summary>
    public int GetCurrentBet()
    {
        return currentBet;
    }

    /// <summary>
    /// Adds balance to the player (e.g., bonus, daily reward).
    /// </summary>
    public void AddBalance(int amount)
    {
        playerBalance += amount;
        UpdateUI();
        OnBalanceChanged?.Invoke(playerBalance);
    }
}
