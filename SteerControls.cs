using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SteerControls : MonoBehaviour
{
    public Slider steeringSlider;
    private PlayerInput playerInput;
    private float steering;

    private float currentY;
    private float velocityY = 0f;
    private float smoothTime = 0.1f;    

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        steering = playerInput.actions["Steer"].ReadValue<float>();
        steeringSlider.value = (steering + 1f) / 2f;
    }
}
