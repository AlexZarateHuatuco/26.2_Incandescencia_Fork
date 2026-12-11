
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class JumpscareController : MonoBehaviour
{
    [Header("Imagenes")]
    public Image jumpscareImage;
    public Sprite[] frames;

    [Header("Tiempos")]
    public float[] frameDurations =
    {
        0.15f, 0.12f, 0.10f, 0.08f, 0.35f
    };

    public float blackDuration = 0.7f;
    [Header("Temblor")]
    public float shakeIntensity = 12f;
    public UnityEvent onJumpscareFinished = new UnityEvent();

    private bool isPlaying = false;

    [Header("Sonidos")]
    public AudioSource jumpscareSound;
    public AudioSource ambientSound;
    public float attackDelay = 0.6f;
    void Start()
    {
        if (jumpscareImage != null)
        {
            jumpscareImage.enabled = false;
        }
    }

    [ContextMenu("Probar Jumpscare")]
    public void PlayJumpscare()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (isPlaying == true)
        {
            return;
        }

        if (jumpscareImage == null)
        {
            Debug.Log("Falta asignar la imagen del jumpscare.");
            return;
        }

        if (frames.Length == 0 ||
            frames.Length != frameDurations.Length)
        {
            Debug.Log("Revisa las imagenes y sus tiempos.");
            return;
        }

        StartCoroutine(JumpscareSequence());
    }


    IEnumerator JumpscareSequence()
    {
        if (ambientSound != null)
        {
            ambientSound.Stop();
        }

        if (jumpscareSound != null)
        {
            jumpscareSound.Play();
        }

        yield return new WaitForSecondsRealtime(attackDelay);
        isPlaying = true;

        Vector2 originalPosition =
            jumpscareImage.rectTransform.anchoredPosition;

        jumpscareImage.color = Color.white;
        jumpscareImage.preserveAspect = true;
        jumpscareImage.enabled = true;

        for (int i = 0; i < frames.Length; i++)
        {
            jumpscareImage.sprite = frames[i];

            float elapsedTime = 0f;

            while (elapsedTime < frameDurations[i])
            {
                float intensity = shakeIntensity;

                if (i == frames.Length - 1)
                {
                    intensity = shakeIntensity * 1.5f;
                }

                float x = Random.Range(-intensity, intensity);
                float y = Random.Range(-intensity, intensity);

                jumpscareImage.rectTransform.anchoredPosition =
                    originalPosition + new Vector2(x, y);

                yield return null;

                elapsedTime += Time.unscaledDeltaTime;
            }
        }

        jumpscareImage.rectTransform.anchoredPosition =
            originalPosition;

        jumpscareImage.sprite = null;
        jumpscareImage.preserveAspect = false;
        jumpscareImage.color = Color.black;

        yield return new WaitForSecondsRealtime(blackDuration);

        onJumpscareFinished.Invoke();
    }

}
