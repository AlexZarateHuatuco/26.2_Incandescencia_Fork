
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MonsterSummonManager : MonoBehaviour
{
    [SerializeField][Min(0.0f)] private float countdown;
    [SerializeField] private MonsterSpawner spawner;
    [SerializeField] private JumpscareController jumpscareController;

    [Header("Sonido del capullo")]
    public AudioSource cocoonSound;
    public float warningTime = 5f;

    public int monsterTeleportStep = 26;

    private List<LightSrcComponent> lights = new();
    private bool monsterHasBeenSummoned = false;
    private bool warningPlayed = false;
    private int activeLightsCount = 0;
    private float backupCountdown;

    public float CountdownTimer => countdown;

    private void Awake()
    {
        backupCountdown = countdown;

        lights = FindObjectsByType<LightSrcComponent>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        ).ToList();

        foreach (LightSrcComponent light in lights)
        {
            light.OnStateChanged += HandleLightsStateChanged;
        }

        if (cocoonSound == null)
        {
            Debug.LogWarning("Falta asignar el sonido del capullo.");
        }
    }

    private void Update()
    {
        if (!spawner)
            return;

        if (countdown > 0.0f && activeLightsCount > 0)
        {
            countdown = Mathf.Max(countdown - Time.deltaTime, 0);

            if (countdown <= warningTime && countdown > 0 && !warningPlayed)
            {
                if (cocoonSound != null)
                {
                    cocoonSound.Play();
                }

                warningPlayed = true;
            }
        }

        if (!monsterHasBeenSummoned && countdown == 0.0f)
        {
            Summon();
            monsterHasBeenSummoned = true;
        }
    }

    private void HandleLightsStateChanged(bool isOn)
    {
        if (isOn)
            activeLightsCount++;
        else
            activeLightsCount = Mathf.Max(0, activeLightsCount - 1);

        if (cocoonSound != null && warningPlayed)
        {
            if (activeLightsCount == 0)
                cocoonSound.Pause();
            else
                cocoonSound.UnPause();
        }
    }

    private void Summon()
    {
        if (cocoonSound != null)
        {
            cocoonSound.Stop();
        }

        if (jumpscareController != null)
        {
            jumpscareController.PlayJumpscare();
        }
        else
        {
            Debug.LogError("Falta asignar el jumpscare.");
        }
    }

    public void ResetTimer()
    {
        countdown = backupCountdown;

        warningPlayed = false;

        if (cocoonSound != null)
        {
            cocoonSound.Stop();
        }

        Transform spawnerTransform = spawner.transform.parent;

        spawnerTransform.position = new Vector3(
            spawnerTransform.position.x,
            spawnerTransform.position.y,
            spawnerTransform.position.z + monsterTeleportStep
        );
    }

    public void SetNewCountdown(float newTime)
    {
        countdown = Mathf.Max(0f, newTime);
        backupCountdown = countdown;
        monsterHasBeenSummoned = false;
    }
}

