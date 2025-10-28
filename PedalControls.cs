using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PedalControls : MonoBehaviour
{
    [Header("Toggle")]
    public Toggle invertThrottleToggle;
    public Toggle invertBrakeToggle;
    public Toggle invertClutchToggle;

    [Space(10)]
    [Header("Pedal Sliders")]
    public Slider throttleSlider;
    public Slider brakeSlider;
    public Slider clutchSlider;

    private PlayerInput playerInput;
    private float throttlePedal;
    private float brakePedal;
    private float clutchPedal;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        Throttle();
        Brake();
        Clutch();
    }

    private void Throttle()
    {
        throttlePedal = playerInput.actions["Throttle"].ReadValue<float>();
        if (invertThrottleToggle.isOn)
        {
            throttlePedal = 1f - throttlePedal;
        }
        throttleSlider.value = throttlePedal;
    }

    private void Brake()
    {
        brakePedal = playerInput.actions["Brake"].ReadValue<float>();
        if (invertBrakeToggle.isOn)
        {
            brakePedal = 1f - brakePedal;
        }
        brakeSlider.value = brakePedal;
    }

    private void Clutch()
    {
        clutchPedal = playerInput.actions["Clutch"].ReadValue<float>();
        if (invertClutchToggle.isOn)
        {
            clutchPedal = 1f - clutchPedal;
        }
        clutchSlider.value = clutchPedal;
    }
}
