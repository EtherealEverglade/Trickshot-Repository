
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class OutOfBoundsManager : MonoBehaviour
{
    [Header("Vignette")]
    [SerializeField] private Volume vignetteVolume;

    private float maxIntensity = 0.25f;
    private float fadeSpeed = 1f;

    private Vignette vignette;
    private float currentIntensity = 0f;
    private float targetIntensity = 0f;

    void Start()
    {
        if (vignetteVolume == null || vignetteVolume.profile == null)
        {
            Debug.LogError("OutOfBoundsManager: Volume or Profile is missing!");
            return;
        }

        if (vignetteVolume.profile.TryGet<Vignette>(out Vignette foundVignette))
        {
            vignette = foundVignette;
            currentIntensity = 0f;
            targetIntensity = 0f;
            vignette.intensity.value = 0f;
        }
        else
        {
            Debug.LogError("OutOfBoundsManager: No Vignette override found!");
        }
    }

    void Update()
    {
        if (vignette == null) return;

        currentIntensity = Mathf.MoveTowards(
            currentIntensity,
            targetIntensity,
            fadeSpeed * Time.deltaTime
        );

        vignette.intensity.value = currentIntensity;
    }

    public void EnterOutOfBounds()
    {
        vignetteVolume.enabled = true;
        targetIntensity = maxIntensity;
    }

    public void ExitOutOfBounds()
    {
        targetIntensity = 0f;
    }
}
