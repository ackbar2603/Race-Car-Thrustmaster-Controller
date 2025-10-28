using UnityEngine;
using UnityEngine.InputSystem;

public class KemalCameraController : MonoBehaviour
{
    public Cameras currentCameraViews = Cameras.LockedOnCar;
    [SerializeField] private GameObject[] cameras;
    [SerializeField] private InputActionReference changeCameraAction;

    private void Awake()
    {
        SetCameraView(Cameras.LockedOnCar);
    }

    private void OnEnable()
    {
        changeCameraAction?.action.Enable();
    }

    private void OnDisable()
    {
        changeCameraAction?.action.Disable();
    }

    private void Update()
    {
        if (changeCameraAction.action.triggered)
        {
            OnSwitchCamera();
        }
    }

    public void OnSwitchCamera()
    {
        currentCameraViews = (Cameras)(((int)currentCameraViews + 1) % cameras.Length);
        SetCameraView(currentCameraViews);
    }

    private void SetCameraView(Cameras view)
    {
        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].SetActive(i == (int)view);
        }
    }
}
