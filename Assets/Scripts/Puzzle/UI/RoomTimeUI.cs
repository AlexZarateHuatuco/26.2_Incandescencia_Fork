using System;
using UnityEngine;
using TMPro;

public class RoomTimeUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI averageTimeText;
    [SerializeField] private TextMeshProUGUI bestTimeText;
    [SerializeField] private float currentRoomTimer = 0f;
    [SerializeField] private float totalRoomTime = 0f;
    [SerializeField] private float bestRoomTime = -1f;
    [SerializeField] private int completedRoomsCount = 0;

    public static RoomTimeUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        RefreshUI();
    }

    private void Update()
    {
        currentRoomTimer += Time.deltaTime;
    }

    public void RegisterRoomCompleted()
    {
        completedRoomsCount++;
        totalRoomTime += currentRoomTimer;

        if (currentRoomTimer >= 0.5f)
        {
            if (bestRoomTime < 0f || currentRoomTimer < bestRoomTime)
            {
                bestRoomTime = currentRoomTimer;
            }
        }

        currentRoomTimer = 0f;
        RefreshUI();
    }

    public float GetAverageRoomTime()
    {
        if (completedRoomsCount > 0)
        {
            return totalRoomTime / completedRoomsCount;
        }
        else
        {
            return 0f;
        }
    }

    public float GetBestRoomTime()
    {
        if (bestRoomTime >= 0f)
        {
            return bestRoomTime;
        }
        else
        {
            return 0f;
        }
    }

    public string FormatMinutestoSeconds(float timeInSeconds)
    {
        if (timeInSeconds < 0f)
        {
            timeInSeconds = 0f;
        }

        int totalSeconds = Mathf.FloorToInt(timeInSeconds);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        return $"{minutes:00}:{seconds:00}";
    }

    private void RefreshUI()
    {
        if (averageTimeText != null)
        {
            if (completedRoomsCount > 0)
            {
                averageTimeText.text = $"AverageTime: {FormatMinutestoSeconds(GetAverageRoomTime())}";
            }
            else
            {
                averageTimeText.text = "AverageTime: --";
            }
        }

        if (bestTimeText != null)
        {
            if (completedRoomsCount > 0)
            {
                bestTimeText.text = $"BestTime: {FormatMinutestoSeconds(GetBestRoomTime())}";
            }
            else
            {
                bestTimeText.text = "BestTime: --";
            }
        }
    }
}
