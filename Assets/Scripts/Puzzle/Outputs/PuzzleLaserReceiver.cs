using UnityEngine;

public class PuzzleLaserReceiver : PuzzleComponent
{

    [SerializeField] private FibonacciTime fibonacciTime;
    [SerializeField] private RoomTimeUI roomTimeUI;
    
    private bool isHitThisFrame = false;
    private bool hasCompletedOnce = false;

    private void LateUpdate()
    {
        if (isHitThisFrame)
        {
            if (!isActive)
            {
                AudioManager.Instance.SFXActivationBeamReceiver();
                Activate();

                if (!hasCompletedOnce)
                {
                    hasCompletedOnce = true;

                    if (fibonacciTime != null)
                    {
                        fibonacciTime.CompleteRoom();
                    }
                    else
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
                    }
                }
            }
        }
        else
        {
            if (isActive)
            {
                AudioManager.Instance.SFXDeactivation();
                Deactivate();
            }
        }
        isHitThisFrame = false;
    }

    public void OnLaserHit()
    {
        isHitThisFrame = true;
    }
}
