using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages UI elements and interactions for the slot machine game.
/// Handles button clicks, animations, and text updates.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private SlotGameManager gameManager;
    
    [Header("Button References")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button increaseBetButton;
    [SerializeField] private Button decreaseBetButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Button maxBetButton;
    
    [Header("Text References")]
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text lastWinText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text winMultiplierText;

    [Header("Panel References")]
    [SerializeField] private CanvasGroup winEffectPanel;
    [SerializeField] private CanvasGroup messagePanel;
    
    [Header("Animation Settings")]
    [SerializeField] private float messageDisplayDuration = 3f;
    [SerializeField] private float winEffectDuration = 2f;
    
    private CanvasGroup spinButtonCanvasGroup;
    private Coroutine messageCoroutine;
    private Coroutine winEffectCoroutine;

    private void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<SlotGameManager>();
        }

        // Get or add CanvasGroup for button fade effect
        spinButtonCanvasGroup = spinButton.GetComponent<CanvasGroup>();
        if (spinButtonCanvasGroup == null)
        {
            spinButtonCanvasGroup = spinButton.gameObject.AddComponent<CanvasGroup>();
        }

        // Register button callbacks
        RegisterButtonCallbacks();
        
        // Register game events
        if (gameManager != null)
        {
            gameManager.OnWin += HandleWinEvent;
            gameManager.OnBalanceChanged += HandleBalanceChanged;
        }

        UpdateUI();
    }

    private void OnDestroy()
    {
        // Unregister events
        if (gameManager != null)
        {
            gameManager.OnWin -= HandleWinEvent;
            gameManager.OnBalanceChanged -= HandleBalanceChanged;
        }
    }

    /// <summary>
    /// Registers all button click callbacks.
    /// </summary>
    private void RegisterButtonCallbacks()
    {
        if (spinButton != null)
            spinButton.onClick.AddListener(OnSpinButtonClicked);
        
        if (increaseBetButton != null)
            increaseBetButton.onClick.AddListener(OnIncreaseBetClicked);
        
        if (decreaseBetButton != null)
            decreaseBetButton.onClick.AddListener(OnDecreaseBetClicked);
        
        if (resetButton != null)
            resetButton.onClick.AddListener(OnResetButtonClicked);
        
        if (maxBetButton != null)
            maxBetButton.onClick.AddListener(OnMaxBetClicked);
    }

    /// <summary>
    /// Called when the spin button is clicked.
    /// </summary>
    private void OnSpinButtonClicked()
    {
        if (gameManager != null)
        {
            gameManager.OnSpinButtonPressed();
            PlayButtonClickEffect();
        }
    }

    /// <summary>
    /// Called when the increase bet button is clicked.
    /// </summary>
    private void OnIncreaseBetClicked()
    {
        if (gameManager != null)
        {
            gameManager.IncreaseBet();
            PlayButtonClickEffect();
        }
    }

    /// <summary>
    /// Called when the decrease bet button is clicked.
    /// </summary>
    private void OnDecreaseBetClicked()
    {
        if (gameManager != null)
        {
            gameManager.DecreaseBet();
            PlayButtonClickEffect();
        }
    }

    /// <summary>
    /// Called when the reset button is clicked.
    /// </summary>
    private void OnResetButtonClicked()
    {
        if (gameManager != null)
        {
            gameManager.ResetGame();
            PlayButtonClickEffect();
        }
    }

    /// <summary>
    /// Called when the max bet button is clicked.
    /// </summary>
    private void OnMaxBetClicked()
    {
        if (gameManager != null)
        {
            int balance = gameManager.GetBalance();
            gameManager.SetBet(Mathf.Max(1, balance / 10)); // Max bet is 1/10 of balance
            PlayButtonClickEffect();
        }
    }

    /// <summary>
    /// Handles win event from game manager.
    /// </summary>
    private void HandleWinEvent(int winAmount)
    {
        ShowWinEffect(winAmount);
    }

    /// <summary>
    /// Handles balance change event from game manager.
    /// </summary>
    private void HandleBalanceChanged(int newBalance)
    {
        UpdateUI();
    }

    /// <summary>
    /// Updates all UI text elements.
    /// </summary>
    public void UpdateUI()
    {
        if (gameManager == null)
            return;

        if (balanceText != null)
            balanceText.text = $"Balance: ${gameManager.GetBalance()}";
        
        if (betText != null)
            betText.text = $"Bet: ${gameManager.GetCurrentBet()}";
    }

    /// <summary>
    /// Shows a message on the UI with auto-fade.
    /// </summary>
    public void ShowMessage(string message, float duration = -1)
    {
        if (messageText != null)
            messageText.text = message;

        // Stop existing coroutine
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        // Start new display
        if (duration < 0)
            duration = messageDisplayDuration;
        
        messageCoroutine = StartCoroutine(DisplayMessageWithFade(duration));
    }

    /// <summary>
    /// Displays a message with fade-in and fade-out animation.
    /// </summary>
    private IEnumerator DisplayMessageWithFade(float duration)
    {
        if (messagePanel == null)
            yield break;

        messagePanel.alpha = 0f;
        
        // Fade in
        float elapsed = 0f;
        while (elapsed < 0.2f)
        {
            elapsed += Time.deltaTime;
            messagePanel.alpha = Mathf.Lerp(0f, 1f, elapsed / 0.2f);
            yield return null;
        }
        messagePanel.alpha = 1f;

        // Wait
        yield return new WaitForSeconds(duration);

        // Fade out
        elapsed = 0f;
        while (elapsed < 0.2f)
        {
            elapsed += Time.deltaTime;
            messagePanel.alpha = Mathf.Lerp(1f, 0f, elapsed / 0.2f);
            yield return null;
        }
        messagePanel.alpha = 0f;
    }

    /// <summary>
    /// Shows the win effect animation and text.
    /// </summary>
    private void ShowWinEffect(int winAmount)
    {
        if (winEffectCoroutine != null)
            StopCoroutine(winEffectCoroutine);

        if (winMultiplierText != null)
            winMultiplierText.text = $"+${winAmount}";

        winEffectCoroutine = StartCoroutine(PlayWinEffectAnimation());
    }

    /// <summary>
    /// Animates the win effect panel.
    /// </summary>
    private IEnumerator PlayWinEffectAnimation()
    {
        if (winEffectPanel == null)
            yield break;

        winEffectPanel.alpha = 0f;
        
        // Fade and scale in
        float elapsed = 0f;
        Vector3 startScale = winEffectPanel.transform.localScale;
        Vector3 targetScale = startScale * 1.2f;

        while (elapsed < 0.3f)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / 0.3f;
            
            winEffectPanel.alpha = Mathf.Lerp(0f, 1f, progress);
            winEffectPanel.transform.localScale = Vector3.Lerp(startScale, targetScale, progress);
            
            yield return null;
        }

        // Hold
        yield return new WaitForSeconds(1f);

        // Fade and scale out
        elapsed = 0f;
        while (elapsed < 0.3f)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / 0.3f;
            
            winEffectPanel.alpha = Mathf.Lerp(1f, 0f, progress);
            winEffectPanel.transform.localScale = Vector3.Lerp(targetScale, startScale, progress);
            
            yield return null;
        }

        winEffectPanel.alpha = 0f;
    }

    /// <summary>
    /// Plays a button click effect (visual feedback).
    /// </summary>
    private void PlayButtonClickEffect()
    {
        AudioManager.Instance.PlayButtonClick();
        StartCoroutine(PlayButtonScaleEffect(spinButton.gameObject));
    }

    /// <summary>
    /// Animates a button press effect.
    /// </summary>
    private IEnumerator PlayButtonScaleEffect(GameObject button)
    {
        RectTransform rectTransform = button.GetComponent<RectTransform>();
        if (rectTransform == null)
            yield break;

        Vector3 originalScale = rectTransform.localScale;
        Vector3 pressedScale = originalScale * 0.95f;

        // Press down
        float elapsed = 0f;
        while (elapsed < 0.1f)
        {
            elapsed += Time.deltaTime;
            rectTransform.localScale = Vector3.Lerp(originalScale, pressedScale, elapsed / 0.1f);
            yield return null;
        }

        // Release
        elapsed = 0f;
        while (elapsed < 0.1f)
        {
            elapsed += Time.deltaTime;
            rectTransform.localScale = Vector3.Lerp(pressedScale, originalScale, elapsed / 0.1f);
            yield return null;
        }

        rectTransform.localScale = originalScale;
    }

    /// <summary>
    /// Disables the spin button during spinning.
    /// </summary>
    public void SetSpinButtonInteractable(bool isInteractable)
    {
        if (spinButton != null)
            spinButton.interactable = isInteractable;
    }

    /// <summary>
    /// Gets the current bet text value.
    /// </summary>
    public string GetBetDisplay()
    {
        return betText != null ? betText.text : "N/A";
    }

    /// <summary>
    /// Gets the current balance text value.
    /// </summary>
    public string GetBalanceDisplay()
    {
        return balanceText != null ? balanceText.text : "N/A";
    }
}
