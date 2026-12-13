
using System.Collections;
using UnityEngine;
using TMPro;

public class ARObjectController : MonoBehaviour
{
    [Header("Target Motherboard")]
    [SerializeField]
    private Transform target;

    [Header("Rotation Settings")]
    [SerializeField]
    private float rotationSpeed = 45f;

    [Header("Scale Settings")]
    [SerializeField]
    private float scaleMultiplier = 1.1f;

    [SerializeField]
    private float minScale = 0.2f;

    [SerializeField]
    private float maxScale = 3f;

    [Header("Visual Feedback")]
    [SerializeField]
    private TMP_Text feedbackText;

    [SerializeField]
    private float feedbackDuration = 1.5f;

    [Header("Audio Feedback")]
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip buttonSound;

    [SerializeField, Range(0f, 1f)]
    private float audioVolume = 0.7f;

    private Coroutine feedbackCoroutine;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        Debug.Log("Target Motherboard terhubung!");
    }

    private void PlayButtonSound()
    {
        if (audioSource != null && buttonSound != null)
        {
            audioSource.PlayOneShot(buttonSound, audioVolume);
        }
    }

    private void ShowFeedback(string message)
    {
        if (feedbackText == null)
            return;

        if (feedbackCoroutine != null)
            StopCoroutine(feedbackCoroutine);

        feedbackCoroutine = StartCoroutine(DisplayFeedback(message));
    }

    private IEnumerator DisplayFeedback(string message)
    {
        feedbackText.text = message;
        feedbackText.gameObject.SetActive(true);

        yield return new WaitForSeconds(feedbackDuration);

        feedbackText.text = "";
        feedbackCoroutine = null;
    }

    public void RotateLeft()
    {
        if (target == null)
        {
            Debug.LogError("Target Motherboard NULL!");
            return;
        }

        target.Rotate(Vector3.up, -rotationSpeed, Space.Self);

        PlayButtonSound();
        ShowFeedback("Motherboard diputar ke kiri!");

        Debug.Log("Rotate Left berhasil!");
    }

    public void RotateRight()
    {
        if (target == null)
        {
            Debug.LogError("Target Motherboard NULL!");
            return;
        }

        target.Rotate(Vector3.up, rotationSpeed, Space.Self);

        PlayButtonSound();
        ShowFeedback("Motherboard diputar ke kanan!");

        Debug.Log("Rotate Right berhasil!");
    }

    public void ScaleUp()
    {
        if (target == null)
        {
            Debug.LogError("Target Motherboard NULL!");
            return;
        }

        float currentScale = target.localScale.x;

        if (currentScale >= maxScale)
        {
            Debug.Log("Ukuran sudah maksimal!");
            return;
        }

        float newScale = Mathf.Min(
            currentScale * scaleMultiplier,
            maxScale
        );

        target.localScale = Vector3.one * newScale;

        PlayButtonSound();
        ShowFeedback("Motherboard diperbesar!");

        Debug.Log("Scale Up berhasil: " + newScale);
    }

    public void ScaleDown()
    {
        if (target == null)
        {
            Debug.LogError("Target Motherboard NULL!");
            return;
        }

        float currentScale = target.localScale.x;

        if (currentScale <= minScale)
        {
            Debug.Log("Ukuran sudah minimal!");
            return;
        }

        float newScale = Mathf.Max(
            currentScale / scaleMultiplier,
            minScale
        );

        target.localScale = Vector3.one * newScale;

        PlayButtonSound();
        ShowFeedback("Motherboard diperkecil!");

        Debug.Log("Scale Down berhasil: " + newScale);
    }
}
