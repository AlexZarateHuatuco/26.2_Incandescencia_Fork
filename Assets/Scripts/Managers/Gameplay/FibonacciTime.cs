using UnityEngine;

public class FibonacciTime : MonoBehaviour
{
    [SerializeField] private float baseTime = 30f;
    [SerializeField] private int completeRooms = 0;
    [SerializeField] private float currentTime = 30f;

    [SerializeField] private RoomTimeUI roomTimeUI;

    [SerializeField] private MonsterSummonManager monsterSummonManager;
    public float CurrentTime => currentTime;
    public int CompleteRooms => completeRooms;

    private void Start()
    {
        currentTime = baseTime;
    }

    public void CompleteRoom()
    {
        RoomTimeUI targetRoomTime;
        if (roomTimeUI != null)
        {
            targetRoomTime = roomTimeUI;
        }
        else
        {
            targetRoomTime = RoomTimeUI.Instance;
        }

        if (targetRoomTime != null)
        {
            targetRoomTime.RegisterRoomCompleted();
        }

        completeRooms++;

        int extraFibonacci = ObtainFibonacci(completeRooms);
        currentTime = baseTime + extraFibonacci;

        if (monsterSummonManager != null)
        {
            monsterSummonManager.SetNewCountdown(currentTime);
        }

        Debug.Log($"Sala completada #{completeRooms} | Fibonacci: +{extraFibonacci}s | Tiempo: {currentTime}");
    }

    public int ObtainFibonacci(int n)
    {
        if (n <= 0)
        {
            return 0;
        }

        if (n == 1 || n == 2)
        {
            return 1;
        }

        int before = 1;
        int current = 1;

        for (int i = 3; i <= n; i++)
        {
            int next = before + current;
            before = current;
            current = next;
        }

        return current;
    }
}
