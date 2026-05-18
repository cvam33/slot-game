using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages random number generation for the slot machine.
/// Ensures fair, predictable (seedable) randomization for testing.
/// Can be extended with weighted probabilities if needed.
/// </summary>
public class RNGManager : MonoBehaviour
{
    private static RNGManager instance;
    
    [Header("RNG Configuration")]
    [SerializeField] private bool useFixedSeed = false;
    [SerializeField] private int fixedSeed = 42;
    [SerializeField] private bool logRNGResults = false;
    
    private System.Random rng;
    private List<int> rngHistory = new List<int>();
    private const int MaxHistorySize = 100;

    public static RNGManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<RNGManager>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("RNGManager");
                    instance = obj.AddComponent<RNGManager>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        // Singleton pattern
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        
        // Initialize RNG
        InitializeRNG();
    }

    /// <summary>
    /// Initializes the RNG with either a fixed seed or system time.
    /// </summary>
    private void InitializeRNG()
    {
        if (useFixedSeed)
        {
            rng = new System.Random(fixedSeed);
            Debug.Log($"[RNG] Initialized with fixed seed: {fixedSeed}");
        }
        else
        {
            rng = new System.Random();
            Debug.Log("[RNG] Initialized with system time seed");
        }
    }

    /// <summary>
    /// Gets a random integer between min (inclusive) and max (exclusive).
    /// Standard uniform distribution.
    /// </summary>
    public int GetRandomInt(int min, int max)
    {
        int value = rng.Next(min, max);
        
        if (logRNGResults)
        {
            LogRNGResult(value);
        }

        return value;
    }

    /// <summary>
    /// Gets a random float between 0 and 1.
    /// </summary>
    public float GetRandomFloat()
    {
        return (float)rng.NextDouble();
    }

    /// <summary>
    /// Gets a random float between min and max.
    /// </summary>
    public float GetRandomFloat(float min, float max)
    {
        return min + ((float)rng.NextDouble() * (max - min));
    }

    /// <summary>
    /// Selects a random element from a list.
    /// </summary>
    public T GetRandomElement<T>(List<T> list)
    {
        if (list == null || list.Count == 0)
        {
            Debug.LogError("[RNG] Cannot get random element from null or empty list");
            return default(T);
        }

        int index = GetRandomInt(0, list.Count);
        return list[index];
    }

    /// <summary>
    /// Gets a weighted random selection from a list of values and their weights.
    /// Useful for implementing symbol probabilities.
    /// </summary>
    public int GetWeightedRandomIndex(List<float> weights)
    {
        if (weights == null || weights.Count == 0)
        {
            Debug.LogError("[RNG] Cannot get weighted random from null or empty weights");
            return 0;
        }

        // Calculate total weight
        float totalWeight = 0f;
        foreach (float weight in weights)
        {
            totalWeight += weight;
        }

        // Select based on weights
        float randomValue = GetRandomFloat(0, totalWeight);
        float currentWeight = 0f;

        for (int i = 0; i < weights.Count; i++)
        {
            currentWeight += weights[i];
            if (randomValue <= currentWeight)
            {
                return i;
            }
        }

        // Fallback (shouldn't reach here)
        return weights.Count - 1;
    }

    /// <summary>
    /// Shuffles a list in-place using Fisher-Yates algorithm.
    /// </summary>
    public void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = GetRandomInt(0, i + 1);
            
            // Swap
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    /// <summary>
    /// Returns true with the specified probability (0-1).
    /// Useful for random events.
    /// </summary>
    public bool GetChance(float probability)
    {
        return GetRandomFloat() < probability;
    }

    /// <summary>
    /// Resets the RNG with a new seed.
    /// Useful for testing specific scenarios.
    /// </summary>
    public void ResetWithSeed(int seed)
    {
        rng = new System.Random(seed);
        rngHistory.Clear();
        Debug.Log($"[RNG] Reset with seed: {seed}");
    }

    /// <summary>
    /// Logs an RNG result for analysis and debugging.
    /// </summary>
    private void LogRNGResult(int value)
    {
        rngHistory.Add(value);
        
        // Keep history size reasonable
        if (rngHistory.Count > MaxHistorySize)
        {
            rngHistory.RemoveAt(0);
        }
    }

    /// <summary>
    /// Gets the RNG history for analysis.
    /// </summary>
    public List<int> GetRNGHistory()
    {
        return new List<int>(rngHistory);
    }

    /// <summary>
    /// Clears the RNG history.
    /// </summary>
    public void ClearHistory()
    {
        rngHistory.Clear();
    }

    /// <summary>
    /// Gets statistics about the RNG results.
    /// Useful for fairness verification.
    /// </summary>
    public void PrintStatistics()
    {
        if (rngHistory.Count == 0)
        {
            Debug.Log("[RNG] No history to analyze");
            return;
        }

        float average = 0f;
        int min = int.MaxValue;
        int max = int.MinValue;

        foreach (int value in rngHistory)
        {
            average += value;
            if (value < min) min = value;
            if (value > max) max = value;
        }

        average /= rngHistory.Count;

        Debug.Log($"[RNG Statistics]\n" +
                  $"Total Results: {rngHistory.Count}\n" +
                  $"Average: {average:F2}\n" +
                  $"Min: {min}\n" +
                  $"Max: {max}");
    }
}
