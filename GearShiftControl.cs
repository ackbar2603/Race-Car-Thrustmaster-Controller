using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GearShiftControl : MonoBehaviour
{
    [Header("Gear Images")]
    public Image neutralGear;
    public Image firstGear;
    public Image secondGear;
    public Image thirdGear;
    public Image fourthGear;
    public Image fifthGear;
    public Image sixthGear;
    public Image seventhGear;
    public Image reverseGear;

    [Header("Gear Colors")]
    public Color activeColor = Color.red;
    public Color inActiveColor = Color.white;
    public Color neutralColor = Color.green;

    private PlayerInput playerInput;
    private int currentGear = 0; // 0 = Neutral, 1–7 = gears, -1 = Reverse

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        // Ambil action dari Input Actions
        playerInput.actions["Gear1"].performed += ctx => currentGear = 1;
        playerInput.actions["Gear2"].performed += ctx => currentGear = 2;
        playerInput.actions["Gear3"].performed += ctx => currentGear = 3;
        playerInput.actions["Gear4"].performed += ctx => currentGear = 4;
        playerInput.actions["Gear5"].performed += ctx => currentGear = 5;
        playerInput.actions["Gear6"].performed += ctx => currentGear = 6;
        playerInput.actions["Gear7"].performed += ctx => currentGear = 7;
        playerInput.actions["Gear8 Reverse"].performed += ctx => currentGear = -1;

        // Kalau shifter dilepas → balik ke netral
        playerInput.actions["Gear1"].canceled += ctx => currentGear = 0;
        playerInput.actions["Gear2"].canceled += ctx => currentGear = 0;
        playerInput.actions["Gear3"].canceled += ctx => currentGear = 0;
        playerInput.actions["Gear4"].canceled += ctx => currentGear = 0;
        playerInput.actions["Gear5"].canceled += ctx => currentGear = 0;
        playerInput.actions["Gear6"].canceled += ctx => currentGear = 0;
        playerInput.actions["Gear7"].canceled += ctx => currentGear = 0;
        playerInput.actions["Gear8 Reverse"].canceled += ctx => currentGear = 0;
    }

    private void Update()
    {
        GearShifting();
    }

    private void ResetAllGears()
    {
        firstGear.color = inActiveColor;
        secondGear.color = inActiveColor;
        thirdGear.color = inActiveColor;
        fourthGear.color = inActiveColor;
        fifthGear.color = inActiveColor;
        sixthGear.color = inActiveColor;
        seventhGear.color = inActiveColor;
        reverseGear.color = inActiveColor;
    }

    private void GearShifting()
    {
        ResetAllGears();

        switch (currentGear)
        {
            case 1:
                firstGear.color = activeColor;
                neutralGear.color = inActiveColor;
                break;
            case 2:
                secondGear.color = activeColor;
                neutralGear.color = inActiveColor;
                break;
            case 3:
                thirdGear.color = activeColor;
                neutralGear.color = inActiveColor;
                break;
            case 4:
                fourthGear.color = activeColor;
                neutralGear.color = inActiveColor;
                break;
            case 5:
                fifthGear.color = activeColor;
                neutralGear.color = inActiveColor;
                break;
            case 6:
                sixthGear.color = activeColor;
                neutralGear.color = inActiveColor;
                break;
            case 7:
                seventhGear.color = activeColor;
                neutralGear.color = inActiveColor;
                break;
            case -1: // Reverse
                reverseGear.color = activeColor;
                neutralGear.color = inActiveColor;
                break;
            default: // Neutral
                neutralGear.color = neutralColor;
                break;
        }
    }
}
