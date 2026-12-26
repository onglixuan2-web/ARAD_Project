using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static event Action<bool> OnPowerModeChanged;
    public static event Action OnAllErrorsTroubleshot;

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;

    [Header("Gameplay Settings")]
    [SerializeField] private float powerModeDuration = 7f;
    [SerializeField] private int ghostEatenPoints = 200;

    [Header("Win / Unlock Goal")]
    [SerializeField] private int totalErrorsToFix = 4;

    public int Score { get; private set; }
    public bool IsGameActive { get; private set; } = false;
    public bool IsPowerModeActive { get; private set; } = false;

    private int errorsFixed = 0;
    private Coroutine powerModeRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        UpdateScoreUI();
    }

    public void StartGame()
    {
        IsGameActive = true;
    }

    public void AddScore(int points)
    {
        Score += points;
        UpdateScoreUI();
    }

    public void AddGhostEatenScore()
    {
        AddScore(ghostEatenPoints);
        errorsFixed++;

        if (errorsFixed >= totalErrorsToFix)
        {
            OnAllErrorsTroubleshot?.Invoke();
            Debug.Log("All errors troubleshot! Exit unlocked.");
        }
    }

    public void ActivatePowerMode()
    {
        if (powerModeRoutine != null)
        {
            StopCoroutine(powerModeRoutine);
        }
        powerModeRoutine = StartCoroutine(PowerModeTimer());
    }

    private IEnumerator PowerModeTimer()
    {
        IsPowerModeActive = true;
        OnPowerModeChanged?.Invoke(true);

        yield return new WaitForSeconds(powerModeDuration);

        IsPowerModeActive = false;
        OnPowerModeChanged?.Invoke(false);
        powerModeRoutine = null;
    }

    public void OnPlayerCaught()
    {
        IsGameActive = false;
        Debug.Log("Game Over! Final Score: " + Score);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {Score}";
        }
    }
}