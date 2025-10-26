using System;
using UnityEngine;

public class GameTimeManager : MonoBehaviour
{
    public static GameTimeManager Instance { get; private set; }

    [Header("Time Settings")]
    [SerializeField] private float startHour = 8f; // 8:00 AM
    [SerializeField] private float timeScale = 60f; // 1 real second = 1 game minute
    [SerializeField] private bool isPaused = false;

    [Header("Day/Night Cycle")]
    [SerializeField] private Light sunLight;
    [SerializeField] private Gradient lightColor;
    [SerializeField] private AnimationCurve lightIntensity;

    // Current game time in hours (8.5 = 8:30 AM)
    private float currentTimeInHours;
    private int currentDay = 1;

    // Events
    public event Action<int, int> OnHourChanged;
    public event Action<int> OnDayChanged;
    public event Action<string> OnTimePeriodChanged; // Morning, Afternoon, Evening, Night

    // Time periods
    private string currentTimePeriod = "";
    private readonly string[] timePeriods = { "Night", "Morning", "Afternoon", "Evening" };

    // Properties
    public float CurrentTimeInHours => currentTimeInHours;
    public int CurrentDay => currentDay;
    public bool IsPaused => isPaused;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeTime();
    }

    private void InitializeTime()
    {
        currentTimeInHours = startHour;
        UpdateTimePeriod();
        
        if (sunLight == null)
        {
            sunLight = FindObjectOfType<Light>();
        }
    }

    private void Update()
    {
        if (!isPaused)
        {
            UpdateGameTime();
            UpdateDayNightCycle();
        }
    }

    private void UpdateGameTime()
    {
        // Calculate time progression
        float previousTime = currentTimeInHours;
        currentTimeInHours += Time.deltaTime * timeScale / 3600f; // Convert to hours

        // Check for day rollover
        if (currentTimeInHours >= 24f)
        {
            currentTimeInHours -= 24f;
            currentDay++;
            OnDayChanged?.Invoke(currentDay);
            Debug.Log($"New day: Day {currentDay}");
        }

        // Check for hour change
        int previousHour = Mathf.FloorToInt(previousTime);
        int currentHour = Mathf.FloorToInt(currentTimeInHours);
        
        if (currentHour != previousHour)
        {
            OnHourChanged?.Invoke(currentHour, GetCurrentMinute());
        }

        // Check for time period change
        UpdateTimePeriod();
    }

    private void UpdateTimePeriod()
    {
        string newTimePeriod = GetTimePeriod(currentTimeInHours);
        
        if (newTimePeriod != currentTimePeriod)
        {
            currentTimePeriod = newTimePeriod;
            OnTimePeriodChanged?.Invoke(currentTimePeriod);
            Debug.Log($"Time period changed to: {currentTimePeriod}");
        }
    }

    private void UpdateDayNightCycle()
    {
        if (sunLight != null)
        {
            // Calculate sun position based on time
            float timeNormalized = currentTimeInHours / 24f;
            float sunAngle = (timeNormalized * 360f) - 90f; // -90 to start at sunrise around 6 AM

            sunLight.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);
            
            // Update light color and intensity
            sunLight.color = lightColor.Evaluate(timeNormalized);
            sunLight.intensity = lightIntensity.Evaluate(timeNormalized);
        }
    }

    // Public methods
    public void SetTime(float hours, int day = 1)
    {
        currentTimeInHours = hours;
        currentDay = day;
        UpdateTimePeriod();
    }

    public void SetTimeScale(float newTimeScale)
    {
        timeScale = newTimeScale;
    }

    public void PauseTime()
    {
        isPaused = true;
    }

    public void ResumeTime()
    {
        isPaused = false;
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
    }

    // Getters
    public int GetCurrentHour()
    {
        return Mathf.FloorToInt(currentTimeInHours);
    }

    public int GetCurrentMinute()
    {
        return Mathf.FloorToInt((currentTimeInHours - GetCurrentHour()) * 60f);
    }

    public string GetFormattedTime()
    {
        int hour = GetCurrentHour();
        int minute = GetCurrentMinute();
        string period = hour >= 12 ? "PM" : "AM";
        
        int displayHour = hour % 12;
        if (displayHour == 0) displayHour = 12;
        
        return $"{displayHour:00}:{minute:00} {period}";
    }

    public string GetFormattedDate()
    {
        return $"Day {currentDay}";
    }

    public string GetTimePeriod(float timeInHours = -1f)
    {
        if (timeInHours < 0) timeInHours = currentTimeInHours;
        
        if (timeInHours >= 5f && timeInHours < 12f) return "Morning";
        if (timeInHours >= 12f && timeInHours < 17f) return "Afternoon";
        if (timeInHours >= 17f && timeInHours < 21f) return "Evening";
        return "Night";
    }

    public bool IsDaytime()
    {
        return currentTimeInHours >= 6f && currentTimeInHours < 18f;
    }

    public bool IsNighttime()
    {
        return !IsDaytime();
    }

    public float GetTimeUntil(float targetHour)
    {
        float timeUntil = targetHour - currentTimeInHours;
        if (timeUntil < 0) timeUntil += 24f;
        return timeUntil;
    }

    public bool IsTimeBetween(float startHour, float endHour)
    {
        if (startHour < endHour)
        {
            return currentTimeInHours >= startHour && currentTimeInHours < endHour;
        }
        else
        {
            // Crosses midnight
            return currentTimeInHours >= startHour || currentTimeInHours < endHour;
        }
    }

    // Debug methods
    [ContextMenu("Fast Forward 1 Hour")]
    private void FastForward1Hour()
    {
        currentTimeInHours += 1f;
        if (currentTimeInHours >= 24f)
        {
            currentTimeInHours -= 24f;
            currentDay++;
        }
    }

    [ContextMenu("Fast Forward to Next Day")]
    private void FastForwardToNextDay()
    {
        currentTimeInHours = 6f; // 6 AM
        currentDay++;
    }
}