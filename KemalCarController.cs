using UnityEngine;
using UnityEngine.InputSystem;

public class KemalCarController : MonoBehaviour
{
    [Header("References")]
    public Rigidbody vehicleRB;
    [SerializeField] private KemalWheelFriction kemalWheelFriction;
    [SerializeField] private KemalSoundController kemalSoundController;

    [Header("Car Wheel Colliders")]
    public WheelCollider frontLeftWheelCollider;
    public WheelCollider frontRightWheelCollider;
    public WheelCollider rearLeftWheelCollider;
    public WheelCollider rearRightWheelCollider;
    private WheelCollider[] allWheelColliders;

    [Header("Car Wheel Transforms")]
    public Transform frontLeftWheelMesh;
    public Transform frontRightWheelMesh;
    public Transform rearLeftWheelMesh;
    public Transform rearRightWheelMesh;

    [Header("Car Settings")]
    public bool isStarted = false;
    public float maxForwardSpeed = 120f; // km/h
    public float maxReverseSpeed = 20f;
    public float horsePower = 900f;
    public float brakePower = 4000f;
    public float handBrakeForce = 6000f;
    public float maxSteeringAngle = 35f;
    public float steeringSpeed = 5f;
    public float stopThreshold = 1f;
    public float decelerationFactor = 0.5f;

    [Header("Input Reverse Helpers")]
    public InputReverse throttleReverse;
    public InputReverse clutchReverse;

    private float throttleInput;
    private float clutchInputRaw;

    [Header("Transmission Settings")]
    public TransmissionMode transmissionMode = TransmissionMode.Manual;
    [Range(0f, 1f)] public float clutchThreshold = 0.8f;

    [Header("Driving Type")]
    public DrivingType drivingType = DrivingType.RWD;

    [Header("Gearbox")]
    public Gearbox currentGear = Gearbox.Neutral;
    [Range(0f, 1f)] public float clutchInput = 0f;

    [Header("Engine / RPM")]
    public float minRPM = 600f; // idle
    public float maxRPM = 3000f;
    public float currentRPM = 600f;
    private float idleRPM = 600f;
    private float rpmIncreaseSpeed = 3000f;
    private float rpmDecreaseSpeed = 2000f;

    [Header("Gear speed table (km/h per gear)")]
    public float[] gearSpeeds = { 0f, 15f, 30f, 50f, 80f, 100f, 120f, 140f };

    [Header("Debug Info")]
    public float currentSpeed = 0f;
    public float currentAccelerationValue = 0f;
    public float currentBrakeValue = 0f;
    public float currentHandbrakeValue = 0f;
    public float currentSteerAngle = 0f;
    public float targetSteerAngle = 0f;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference accelerateAction;
    [SerializeField] private InputActionReference brakeAction;
    [SerializeField] private InputActionReference steerAction;
    [SerializeField] private InputActionReference handbrakeAction;
    [SerializeField] private InputActionReference clutchAction;
    [SerializeField] private InputActionReference CarStartandShutDown;

    [Header("Gear Inputs")]
    [SerializeField] private InputActionReference gear1;
    [SerializeField] private InputActionReference gear2;
    [SerializeField] private InputActionReference gear3;
    [SerializeField] private InputActionReference gear4;
    [SerializeField] private InputActionReference gear5;
    [SerializeField] private InputActionReference gear6;
    [SerializeField] private InputActionReference gear7;
    [SerializeField] private InputActionReference reverse;

    [Header("Camera Changing")]
    [SerializeField] private InputActionReference changeCamera;

    private void Awake()
    {
        allWheelColliders = new WheelCollider[]
        {
            frontLeftWheelCollider,
            frontRightWheelCollider,
            rearLeftWheelCollider,
            rearRightWheelCollider
        };
    }

    private void OnEnable()
    {
        accelerateAction?.action.Enable();
        brakeAction?.action.Enable();
        steerAction?.action.Enable();
        handbrakeAction?.action.Enable();
        clutchAction?.action.Enable();
        gear1?.action.Enable();
        gear2?.action.Enable();
        gear3?.action.Enable();
        gear4?.action.Enable();
        gear5?.action.Enable();
        gear6?.action.Enable();
        gear7?.action.Enable();
        reverse?.action.Enable();
        CarStartandShutDown?.action.Enable();
    }

    private void OnDisable()
    {
        accelerateAction?.action.Disable();
        brakeAction?.action.Disable();
        steerAction?.action.Disable();
        handbrakeAction?.action.Disable();
        clutchAction?.action.Disable();
        gear1?.action.Disable();
        gear2?.action.Disable();
        gear3?.action.Disable();
        gear4?.action.Disable();
        gear5?.action.Disable();
        gear6?.action.Disable();
        gear7?.action.Disable();
        reverse?.action.Disable();
        CarStartandShutDown?.action.Disable();
    }

    // === Engine Start/Stop ===
    private void ToggleCar()
    {
        isStarted = !isStarted;

        if (isStarted)
        {
            Debug.Log("Car Started");

            // Mainkan suara start engine
            if (kemalSoundController != null)
                kemalSoundController.PlayEngineStart();
        }
        else
        {
            Debug.Log("Car Stopped");

            // biar mobil langsung berhenti
            frontLeftWheelCollider.motorTorque = 0;
            frontRightWheelCollider.motorTorque = 0;
            rearLeftWheelCollider.motorTorque = 0;
            rearRightWheelCollider.motorTorque = 0;
        }
    }

    private void Update()
    {
        // Toggle engine
        if (CarStartandShutDown != null && CarStartandShutDown.action.WasPressedThisFrame())
            ToggleCar();

        float rawThrottle = accelerateAction?.action.ReadValue<float>() ?? 0f;
        float rawClutch = clutchAction?.action.ReadValue<float>() ?? 0f;

        float normalizedThrottle = (1f - rawThrottle) * 0.5f;
        float normalizedClutch = (1f - rawClutch) * 0.5f;

        throttleInput = throttleReverse.Process(normalizedThrottle);
        clutchInput = clutchReverse.Process(normalizedClutch);

        currentAccelerationValue = throttleInput;
        currentBrakeValue = brakeAction?.action.ReadValue<float>() ?? 0f;
        targetSteerAngle = (steerAction?.action.ReadValue<float>() ?? 0f) * maxSteeringAngle;
        currentHandbrakeValue = handbrakeAction?.action.ReadValue<float>() ?? 0f;
    }

    private void DetectGearShift()
    {
        Gearbox newGear = Gearbox.Neutral;

        if (gear1.action.IsPressed()) newGear = Gearbox.First;
        else if (gear2.action.IsPressed()) newGear = Gearbox.Second;
        else if (gear3.action.IsPressed()) newGear = Gearbox.Third;
        else if (gear4.action.IsPressed()) newGear = Gearbox.Fourth;
        else if (gear5.action.IsPressed()) newGear = Gearbox.Fifth;
        else if (gear6.action.IsPressed()) newGear = Gearbox.Sixth;
        else if (gear7.action.IsPressed()) newGear = Gearbox.Seventh;
        else if (reverse.action.IsPressed()) newGear = Gearbox.Reverse;

        if (newGear != currentGear)
        {
            if (clutchInput >= clutchThreshold || newGear == Gearbox.Neutral || newGear == Gearbox.Drive)
            {
                Debug.Log($"Gear shifted to: {newGear}");
                currentGear = newGear;
            }
        }
    }

    private float CalculateTorque()
    {
        if (currentGear == Gearbox.Reverse)
        {
            float gearRPM = Mathf.Clamp((currentSpeed / maxReverseSpeed) * maxRPM, minRPM, maxRPM);
            currentRPM = gearRPM;
            return -horsePower * (1f - (gearRPM / maxRPM)) * currentAccelerationValue; // negatif → mundur
        }

        int gearIndex = (int)currentGear;
        if (gearIndex > 0 && gearIndex < gearSpeeds.Length)
        {
            float gearMaxSpeed = gearSpeeds[gearIndex];
            float gearRPM = Mathf.Clamp((currentSpeed / gearMaxSpeed) * maxRPM, minRPM, maxRPM);
            currentRPM = gearRPM;
            return horsePower * (1f - (gearRPM / maxRPM)) * currentAccelerationValue;
        }

        return 0f;
    }


    private void ApplyMotorTorque(float torque)
    {
        switch (drivingType)
        {
            case DrivingType.RWD:
                rearLeftWheelCollider.motorTorque = torque;
                rearRightWheelCollider.motorTorque = torque;
                break;

            case DrivingType.FWD:
                frontLeftWheelCollider.motorTorque = torque;
                frontRightWheelCollider.motorTorque = torque;
                break;

            case DrivingType.AWD:
                rearLeftWheelCollider.motorTorque = torque / 2f;
                rearRightWheelCollider.motorTorque = torque / 2f;
                frontLeftWheelCollider.motorTorque = torque / 2f;
                frontRightWheelCollider.motorTorque = torque / 2f;
                break;
        }
    }

    private void Acceleration()
    {
        if (!isStarted) return;

        currentSpeed = vehicleRB.linearVelocity.magnitude * 3.6f;

        // RPM sudah di-update di UpdateEngine
        UpdateEngine(currentAccelerationValue);

        if (currentGear == Gearbox.Neutral)
        {
            ApplyMotorTorque(0f); // netral → torque 0
        }
        else
        {
            float torque = CalculateTorque();
            ApplyMotorTorque(torque);
        }
    }

    private void UpdateEngine(float throttle)
    {
        if (!isStarted)
        {
            currentRPM = 0f;
            return;
        }

        if (throttle > 0f)
            currentRPM += throttle * rpmIncreaseSpeed * Time.deltaTime;
        else
            currentRPM -= rpmDecreaseSpeed * Time.deltaTime;

        currentRPM = Mathf.Clamp(currentRPM, idleRPM, maxRPM);
    }

    private void AutoShift()
    {
        if (currentRPM > maxRPM * 0.9f && currentGear < Gearbox.Seventh)
            currentGear++;
        else if (currentRPM < minRPM * 1.5f && currentGear > Gearbox.First)
            currentGear--;
    }

    private void FixedUpdate()
    {
        DetectGearShift();
        Acceleration();
        Steering();
        Breaking();
        Hardbraking();
        Slowdown();
        UpdateWheel(frontLeftWheelCollider, frontLeftWheelMesh);
        UpdateWheel(frontRightWheelCollider, frontRightWheelMesh);
        UpdateWheel(rearLeftWheelCollider, rearLeftWheelMesh);
        UpdateWheel(rearRightWheelCollider, rearRightWheelMesh);
    }

    private void Breaking()
    {
        float brakeForce = currentBrakeValue * brakePower;

        switch (drivingType)
        {
            case DrivingType.FWD:
                frontLeftWheelCollider.brakeTorque = brakeForce * 0.7f;
                frontRightWheelCollider.brakeTorque = brakeForce * 0.7f;
                rearLeftWheelCollider.brakeTorque = brakeForce * 0.3f;
                rearRightWheelCollider.brakeTorque = brakeForce * 0.3f;
                break;
            case DrivingType.RWD:
                frontLeftWheelCollider.brakeTorque = brakeForce * 0.6f;
                frontRightWheelCollider.brakeTorque = brakeForce * 0.6f;
                rearLeftWheelCollider.brakeTorque = brakeForce * 0.4f;
                rearRightWheelCollider.brakeTorque = brakeForce * 0.4f;
                break;
            case DrivingType.AWD:
                frontLeftWheelCollider.brakeTorque = brakeForce * 0.5f;
                frontRightWheelCollider.brakeTorque = brakeForce * 0.5f;
                rearLeftWheelCollider.brakeTorque = brakeForce * 0.5f;
                rearRightWheelCollider.brakeTorque = brakeForce * 0.5f;
                break;
        }
    }

    private void Hardbraking()
    {
        if (currentHandbrakeValue > 0f)
        {
            float hbForce = currentHandbrakeValue * handBrakeForce;
            switch (drivingType)
            {
                case DrivingType.FWD:
                case DrivingType.RWD:
                    rearLeftWheelCollider.brakeTorque = hbForce;
                    rearRightWheelCollider.brakeTorque = hbForce;
                    ModifyRearFriction(0.5f);
                    break;
                case DrivingType.AWD:
                    rearLeftWheelCollider.brakeTorque = hbForce;
                    rearRightWheelCollider.brakeTorque = hbForce;
                    frontLeftWheelCollider.brakeTorque = hbForce * 0.1f;
                    frontRightWheelCollider.brakeTorque = hbForce * 0.1f;
                    ModifyRearFriction(0.6f);
                    break;
            }
        }
        else
        {
            ModifyRearFriction(1f);
        }
    }

    private void ModifyRearFriction(float stiffness)
    {
        WheelFrictionCurve lFriction = rearLeftWheelCollider.sidewaysFriction;
        WheelFrictionCurve rFriction = rearRightWheelCollider.sidewaysFriction;
        lFriction.stiffness = stiffness;
        rFriction.stiffness = stiffness;
        rearLeftWheelCollider.sidewaysFriction = lFriction;
        rearRightWheelCollider.sidewaysFriction = rFriction;
    }

    private void Steering()
    {
        float speedFactor = Mathf.InverseLerp(20, maxForwardSpeed, currentSpeed);
        float adjustedTurn = targetSteerAngle * (1 - speedFactor);
        currentSteerAngle = Mathf.Lerp(currentSteerAngle, adjustedTurn, Time.deltaTime * steeringSpeed);
        frontLeftWheelCollider.steerAngle = currentSteerAngle;
        frontRightWheelCollider.steerAngle = currentSteerAngle;
    }

    private void Slowdown()
    {
        if (currentAccelerationValue == 0 && currentBrakeValue == 0 && currentHandbrakeValue == 0)
        {
            vehicleRB.linearVelocity = Vector3.Lerp(vehicleRB.linearVelocity, Vector3.zero, Time.deltaTime * decelerationFactor);
        }
    }

    private void UpdateWheel(WheelCollider col, Transform mesh)
    {
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.SetPositionAndRotation(pos, rot);
    }
}
