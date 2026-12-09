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

        Debug.Log($"[RoomTimeUI] Sala #{completedRoomsCount} | tiempo: {currentRoomTimer:F2}s | mejor antes: {bestRoomTime:F2}s");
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

    private void RefreshUI()
    {
        if (averageTimeText != null)
        {
            if (completedRoomsCount > 0)
            {
                averageTimeText.text = $"Promedio por sala: {GetAverageRoomTime()}s";
            }
            else
            {
                averageTimeText.text = "Promedio por sala: --";
            }
        }

        if (bestTimeText != null)
        {
            if (completedRoomsCount > 0)
            {
                bestTimeText.text = $"Tiempo más corto: {GetBestRoomTime()}s";
            }
            else
            {
                bestTimeText.text = "Tiempo más corto: --";
            }
        }
    }
}
