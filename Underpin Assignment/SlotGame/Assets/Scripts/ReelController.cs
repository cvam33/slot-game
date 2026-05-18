using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

/// <summary>
/// Handles the spinning animation and symbol display for a single reel.
/// Each reel can spin independently and stop at a randomized or predetermined symbol.
/// </summary>
public class ReelController : MonoBehaviour
{
    [Header("Reel Configuration")]
    [SerializeField] private List<Sprite> symbols = new List<Sprite>();
    [SerializeField] private Image reelImage;
    [SerializeField] private float spinDuration = 0.5f;
    [SerializeField] private AnimationCurve spinEase = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Spin Animation")]
    [SerializeField] private int symbolsPerSecond = 10; // How many symbols flash per second during spin
    [SerializeField] private float spinDeceleration = 1.2f; // Multiplier for smooth deceleration
    
    private int currentSymbolIndex = 0;
    private bool isSpinning = false;
    private Image symbolImage;
    private RectTransform rectTransform;
    
    // Event for when reel finishes spinning
    public System.Action<int> OnReelStopped;

    private void Awake()
    {
        symbolImage = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
        
        if (symbols.Count == 0)
        {
            Debug.LogError($"Reel {gameObject.name} has no symbols assigned!", gameObject);
        }
    }

    /// <summary>
    /// Spins the reel and stops at a random symbol.
    /// </summary>
    public void StartSpin()
    {
        if (isSpinning)
            return;

        StartCoroutine(SpinReel());
    }

    /// <summary>
    /// Spins the reel and stops at a specific symbol index.
    /// Used for testing and guaranteed wins.
    /// </summary>
    public void StartSpinToSymbol(int targetSymbolIndex)
    {
        if (isSpinning)
            return;

        if (targetSymbolIndex < 0 || targetSymbolIndex >= symbols.Count)
        {
            Debug.LogWarning($"Invalid target symbol index: {targetSymbolIndex}");
            return;
        }

        StartCoroutine(SpinReelToTarget(targetSymbolIndex));
    }

    /// <summary>
    /// Coroutine for spinning to a random symbol.
    /// </summary>
    private IEnumerator SpinReel()
    {
        isSpinning = true;
        
        // Spin for the specified duration
        float elapsedTime = 0f;
        int spins = 0;

        while (elapsedTime < spinDuration)
        {
            elapsedTime += Time.deltaTime;
            
            // Display symbols rapidly to create spinning effect
            spins = Mathf.FloorToInt((elapsedTime / spinDuration) * spinDuration * symbolsPerSecond);
            currentSymbolIndex = (spins % symbols.Count);
            
            UpdateDisplay();
            yield return null;
        }

        // Stop at a random symbol
        int randomSymbol = Random.Range(0, symbols.Count);
        currentSymbolIndex = randomSymbol;
        UpdateDisplay();

        isSpinning = false;
        OnReelStopped?.Invoke(currentSymbolIndex);
    }

    /// <summary>
    /// Coroutine for spinning to a specific target symbol.
    /// </summary>
    private IEnumerator SpinReelToTarget(int targetSymbolIndex)
    {
        isSpinning = true;
        float elapsedTime = 0f;

        while (elapsedTime < spinDuration)
        {
            elapsedTime += Time.deltaTime;
            
            // Calculate progress (0 to 1)
            float progress = elapsedTime / spinDuration;
            
            // Use easing curve for smooth deceleration
            float easeProgress = spinEase.Evaluate(progress);
            
            // More symbols at start, fewer at end (deceleration)
            int spins = Mathf.FloorToInt(easeProgress * spinDuration * symbolsPerSecond * spinDeceleration);
            currentSymbolIndex = (spins % symbols.Count);
            
            UpdateDisplay();
            yield return null;
        }

        // Ensure we land exactly on target
        currentSymbolIndex = targetSymbolIndex;
        UpdateDisplay();

        isSpinning = false;
        OnReelStopped?.Invoke(currentSymbolIndex);
    }

    /// <summary>
    /// Updates the displayed symbol image.
    /// </summary>
    private void UpdateDisplay()
    {
        if (currentSymbolIndex >= 0 && currentSymbolIndex < symbols.Count)
        {
            symbolImage.sprite = symbols[currentSymbolIndex];
        }
    }

    /// <summary>
    /// Gets the current symbol index of this reel.
    /// </summary>
    public int GetCurrentSymbolIndex()
    {
        return currentSymbolIndex;
    }

    /// <summary>
    /// Gets the symbol sprite at a specific index.
    /// </summary>
    public Sprite GetSymbolAtIndex(int index)
    {
        if (index >= 0 && index < symbols.Count)
            return symbols[index];
        return null;
    }

    /// <summary>
    /// Gets the total number of symbols in this reel.
    /// </summary>
    public int GetSymbolCount()
    {
        return symbols.Count;
    }

    /// <summary>
    /// Checks if the reel is currently spinning.
    /// </summary>
    public bool IsSpinning()
    {
        return isSpinning;
    }
}
