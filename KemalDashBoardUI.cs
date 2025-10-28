using TMPro;
using UnityEngine;

public class KemalDashBoardUI : MonoBehaviour
{
    [Header("References")]
    public KemalCarController carController;

    [Header("Speedometer Settings")]
    public RectTransform speedNeedle;
    public float speedMinAngle = 130f;   // posisi jarum saat 0 km/h
    public float speedMaxAngle = -130f;  // posisi jarum saat max speed
    public float maxSpeed = 240f;        // skala speedometer (contoh 240 km/h)

    [Header("Tachometer Settings")]
    public RectTransform rpmNeedle;
    public float rpmMinAngle = 130f;     // posisi jarum saat idle
    public float rpmMaxAngle = -130f;    // posisi jarum saat redline
    public float maxRPM = 7000f;         // redline mesin

    [Header("UI Text Display")]
    public TextMeshProUGUI gearText;
    public TextMeshProUGUI speedText;   // tambahan untuk speed angka
    public TextMeshProUGUI rpmText;     // tambahan untuk rpm angka

    private float speedSmooth = 0f;
    private float rpmSmooth = 0f;
    private float speedVelocity;
    private float rpmVelocity;

    private void Update()
    {
        if (carController == null) return;

        UpdateSpeedometer();
        UpdateTachometer();
        UpdateGearText();
        UpdateDigitalTexts(); // <- update angka speed dan rpm
    }

    private void UpdateSpeedometer()
    {
        float speed01 = Mathf.Clamp01(carController.currentSpeed / maxSpeed);
        float targetAngle = Mathf.Lerp(speedMinAngle, speedMaxAngle, speed01);

        // Smooth rotation
        speedSmooth = Mathf.SmoothDamp(speedSmooth, targetAngle, ref speedVelocity, 0.1f);
        speedNeedle.localRotation = Quaternion.Euler(0, 0, speedSmooth);
    }

    private void UpdateTachometer()
    {
        float rpm01 = Mathf.Clamp01(carController.currentRPM / maxRPM);
        float targetAngle = Mathf.Lerp(rpmMinAngle, rpmMaxAngle, rpm01);

        // Smooth rotation
        rpmSmooth = Mathf.SmoothDamp(rpmSmooth, targetAngle, ref rpmVelocity, 0.1f);
        rpmNeedle.localRotation = Quaternion.Euler(0, 0, rpmSmooth);
    }

    private void UpdateGearText()
    {
        string gearLabel = "";

        switch (carController.currentGear)
        {
            case Gearbox.Neutral:
                gearLabel = "N";
                break;
            case Gearbox.Reverse:
                gearLabel = "R";
                break;
            default:
                gearLabel = ((int)carController.currentGear).ToString();
                break;
        }

        gearText.text = gearLabel;
    }

    private void UpdateDigitalTexts()
    {
        // Speed dalam km/h
        speedText.text = $"{carController.currentSpeed:0}";

        // RPM biasanya ribuan, jadi biar rapi dibagi 1000
        rpmText.text = $"{carController.currentRPM:0}";
    }
}
