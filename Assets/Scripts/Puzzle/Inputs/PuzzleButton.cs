using System;
using System.Collections;
using UnityEngine;

public class PuzzleButton : PuzzleComponent, IInteractable
{
    [SerializeField] private bool isToggleMode = false;
    [Header("Non-Toggle Mode")]
    [SerializeField][Min(0.01f)] private float toggleBackTimer = 5.0f;

    [SerializeField] private FibonacciTime fibonacciTime;
    [SerializeField] private RoomTimeUI roomTimeUI;

    private Coroutine toggleCoroutine;
    private float remainingTime = 0.0f;

    public float ToggleBackDuration => toggleBackTimer;
    public float RemainingTime => remainingTime;

    public void Interact()
    {
        if (isToggleMode)
        {
            if (isActive)
                Deactivate();
            else
                Activate();
        }
        else
        {
            if (!isActive)
                Activate();
            else
            {
                remainingTime = toggleBackTimer;
                if (toggleCoroutine != null)
                    StopCoroutine(toggleCoroutine);
                toggleCoroutine = StartCoroutine(ToggleBackCountdown());
            }
        }
    }

    protected override void Activate()
    {
        bool wasActive = isActive;
        base.Activate();

        if (!wasActive)
        {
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

        if (!isToggleMode)
        {
            remainingTime = toggleBackTimer;
            if (toggleCoroutine != null)
                StopCoroutine(toggleCoroutine);
            toggleCoroutine = StartCoroutine(ToggleBackCountdown());
        }

        AudioManager.Instance.SFXActivationDefault();
    }

    protected override void Deactivate()
    {
        if (!isActive)
            return;

        if (toggleCoroutine != null)
        {
            StopCoroutine(toggleCoroutine);
            toggleCoroutine = null;
        }

        remainingTime = 0.0f;
        base.Deactivate();

        AudioManager.Instance.SFXDeactivation();
    }

    private IEnumerator ToggleBackCountdown()
    {
        while (remainingTime > 0.0f)
        {
            remainingTime -= Time.deltaTime;
            yield return null;
        }

        Deactivate();
    }
}
