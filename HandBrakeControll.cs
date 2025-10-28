using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HandBrakeControll : MonoBehaviour
{  
    public Image handBrakeImage;

    private PlayerInput playerInput;
    private float handBrake;

    private float startY = 175f;
    private float endY = -175f;

    private float currentY;
    private float velocityY = 0f;
    private float smoothTime = 0.1f;


    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        currentY = startY;
    }

    private void Update()
    {
        handBrake = playerInput.actions["Handbrake"].ReadValue<float>();

        // Balik nilai karena 1 = tidak ditarik, 0 = ditarik penuh
        float invertedValue = 1f - handBrake;

        // Hitung target posisi Y
        float targetY = Mathf.Lerp(startY, endY, invertedValue);

        // Smooth transition ke targetY
        currentY = Mathf.SmoothDamp(currentY, targetY, ref velocityY, smoothTime);

        // Update posisi image
        Vector3 currentPos = handBrakeImage.rectTransform.localPosition;
        handBrakeImage.rectTransform.localPosition = new Vector3(currentPos.x, currentY, currentPos.z);

    }
}
