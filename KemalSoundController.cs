using UnityEngine;

public class KemalSoundController : MonoBehaviour
{
    [Header("References")]
    public KemalCarController carController;

    [Header("Audio Sources")]
    public AudioSource engineSource;       // loop RPM-based
    public AudioSource startEngineSource;  // suara start engine
    public AudioSource idleEngineSource;   // idle engine
    public AudioSource clutchSource;       // clutch press/release
    public AudioSource grindSource;        // gear grinding

    [Header("Engine Settings")]
    public float minPitch = 0.8f;
    public float maxPitch = 2.0f;
    public float minVolume = 0.3f;
    public float maxVolume = 1.0f;

    private void Start()
    {
        if (carController == null)
            carController = GetComponentInParent<KemalCarController>();

        if (engineSource != null)
        {
            engineSource.loop = true;
            if (!engineSource.isPlaying) engineSource.Play();
        }

        if (startEngineSource != null && carController.isStarted)
        {
            startEngineSource.Play();
        }

        if (idleEngineSource != null)
        {
            idleEngineSource.loop = true;
            idleEngineSource.volume = 0f;
            if (!idleEngineSource.isPlaying) idleEngineSource.Play();
        }
    }

    private void Update()
    {
        if (carController == null) return;

        // Mesin mati
        if (!carController.isStarted)
        {
            engineSource.volume = 0f;
            engineSource.pitch = minPitch;
            idleEngineSource.volume = 0f;
            return;
        }

        // Update engine pitch & volume
        float rpmNormalized = (carController.currentRPM - carController.minRPM) /
                              (carController.maxRPM - carController.minRPM);
        rpmNormalized = Mathf.Clamp01(rpmNormalized);

        float targetPitch = Mathf.Lerp(minPitch, maxPitch, rpmNormalized);
        float targetVolume = Mathf.Lerp(minVolume, maxVolume, rpmNormalized);

        engineSource.pitch = Mathf.Lerp(engineSource.pitch, targetPitch, Time.deltaTime * 5f);
        engineSource.volume = Mathf.Lerp(engineSource.volume, targetVolume, Time.deltaTime * 5f);

        // --- IDLE LOGIC ---
        if (carController.currentSpeed < 0.1f)
        {
            idleEngineSource.volume = Mathf.Lerp(idleEngineSource.volume, 1f, Time.deltaTime * 5f);
        }
        else
        {
            idleEngineSource.volume = Mathf.Lerp(idleEngineSource.volume, 0f, Time.deltaTime * 5f);
        }
    }

    // === SOUND EVENTS ===
    public void PlayClutch(bool pressed)
    {
        if (clutchSource == null) return;
        clutchSource.Play();
    }

    public void PlayGearGrind()
    {
        if (grindSource != null)
            grindSource.Play();
    }

    public void PlayEngineStart()
    {
        if (startEngineSource != null)
            startEngineSource.Play();
    }
}
