using UnityEngine;
using UnityEngine.InputSystem;

public class KemalCarControllerAutomatic : MonoBehaviour
{
    public Rigidbody vehicleRB;

    [Header("References")]
    public IkmalWheelFriction ikmalWheelFriction;

    [Header("Car Wheel Coliders")]
    public WheelCollider frontLeftWheelCollider;
    public WheelCollider frontRightWheelCollider;
    public WheelCollider rearLeftWheelCollider;
    public WheelCollider rearRightWheelCollider;
    WheelCollider[] allWheelColliders;

    [Header("Car Wheel Transforms")]
    public Transform frontLeftWheelMesh;
    public Transform frontRightWheelMesh;
    public Transform rearLeftWheelMesh;
    public Transform rearRightWheelMesh;

    [Header("Car Settings")] //All of these numbers are default and can be changed
    public bool isStarted = true;

    public float maxForwardSpeed = 200f;
    public float maxReverseSpeed = 50f;
    public float horsePower = 1000f;
    public float brakePower = 2000f;
    public float handBrakeForce = 3000f;
    public float maxSteeringAngle = 35f;
    public float steeringSpeed = 5f;
    public float stopThreshold = 1f;
    public float decelerationFactor = 0.5f;
    public float maxSteeringWheelRotation = 100f;


    [Header("Driving Type")]
    public DrivingType drivingType = DrivingType.RWD;

    [Header("Gearbox")]
    public Gearbox currentGear = Gearbox.Drive;

    [Header("Debuging Information")]
    public bool stationary = true;
    public float currentSpeed = 0f;
    public float currentAccelerationValue = 0f;
    public float currentBrakeValue = 0f;
    public float currentHandbrakeValue = 0f;
    public float currentSteerAngle = 0f;
    public float targetSteerAngle = 0f;
    public float FrontLeftWheelRPM = 0f;
    public float FrontRightWheelRPM = 0f;
    public float RearLeftWheelRPM = 0f;
    public float RearRightWheelRPM = 0f;

    public float speedFactor = 0f;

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

    private void OnStartCar()
    {
        isStarted = !isStarted;
    }

    private void OnAccelerate(InputValue accelerationValue)
    {
        currentAccelerationValue = accelerationValue.Get<float>();
    }

    private void Acceleration()
    {
        if (isStarted)
        {
            if (currentGear == Gearbox.Drive)
            {
                speedFactor = Mathf.InverseLerp(0, maxForwardSpeed, currentSpeed);
                float currentMotorTorque = Mathf.Lerp(horsePower, 0, speedFactor);

                if (currentAccelerationValue > 0f && currentSpeed < maxForwardSpeed)
                {
                    if (drivingType == DrivingType.RWD)
                    {
                        rearLeftWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                        rearRightWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                    }
                    else if (drivingType == DrivingType.FWD)
                    {
                        frontLeftWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                        frontRightWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                    }
                    else if (drivingType == DrivingType.AWD)
                    {
                        frontLeftWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                        frontRightWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                        rearLeftWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                        rearRightWheelCollider.motorTorque = currentMotorTorque * currentAccelerationValue;
                    }
                }
                else
                {
                    frontLeftWheelCollider.motorTorque = 0;
                    frontRightWheelCollider.motorTorque = 0;
                    rearLeftWheelCollider.motorTorque = 0;
                    rearRightWheelCollider.motorTorque = 0;
                }
            }
            if (currentGear == Gearbox.Reverse)
            {
                if (currentAccelerationValue > 0f && currentSpeed > -maxReverseSpeed)
                {
                    currentAccelerationValue = 1;

                    if (drivingType == DrivingType.RWD)
                    {
                        rearLeftWheelCollider.motorTorque = -currentAccelerationValue * horsePower;
                        rearRightWheelCollider.motorTorque = -currentAccelerationValue * horsePower;
                    }
                    else if (drivingType == DrivingType.FWD)
                    {
                        frontLeftWheelCollider.motorTorque = -currentAccelerationValue * horsePower;
                        frontRightWheelCollider.motorTorque = -currentAccelerationValue * horsePower;
                    }
                    else if (drivingType == DrivingType.AWD)
                    {
                        frontLeftWheelCollider.motorTorque = -currentAccelerationValue * horsePower;
                        frontRightWheelCollider.motorTorque = -currentAccelerationValue * horsePower;
                        rearLeftWheelCollider.motorTorque = -currentAccelerationValue * horsePower;
                        rearRightWheelCollider.motorTorque = -currentAccelerationValue * horsePower;
                    }

                }
                else
                {
                    frontLeftWheelCollider.motorTorque = 0;
                    frontRightWheelCollider.motorTorque = 0;
                    rearLeftWheelCollider.motorTorque = 0;
                    rearRightWheelCollider.motorTorque = 0;
                }
            }
        }
    }

    private void OnBrake(InputValue brakeValue)
    {
        currentBrakeValue = brakeValue.Get<float>();
    }

    private void OnHandbrake(InputValue handbrakeValue)
    {
        currentHandbrakeValue = handbrakeValue.Get<float>();

        if (isStarted)
        {
            if (currentHandbrakeValue > 0)
            {
                if (ikmalWheelFriction != null)
                {
                    ikmalWheelFriction.StartDrifting(currentHandbrakeValue);
                }
            }
            else
            {
                if (ikmalWheelFriction != null)
                {
                    ikmalWheelFriction.StopDrifting();
                }
            }
        }
    }

    private void Breaking()
    {
        if (currentBrakeValue > 0f)
        {
            frontLeftWheelCollider.brakeTorque = currentBrakeValue * brakePower;
            frontRightWheelCollider.brakeTorque = currentBrakeValue * brakePower;
        }
        else
        {
            frontLeftWheelCollider.brakeTorque = 0;
            frontRightWheelCollider.brakeTorque = 0;
        }
    }

    private void Hardbraking()
    {
        if (currentHandbrakeValue > 0f)
        {
            rearLeftWheelCollider.motorTorque = 0;
            rearRightWheelCollider.motorTorque = 0;
            rearLeftWheelCollider.brakeTorque = currentHandbrakeValue * handBrakeForce;
            rearRightWheelCollider.brakeTorque = currentHandbrakeValue * handBrakeForce;
        }
        else
        {
            rearLeftWheelCollider.brakeTorque = 0;
            rearRightWheelCollider.brakeTorque = 0;
        }
    }

    private void OnSteer(InputValue turnValue)
    {
        targetSteerAngle = turnValue.Get<float>() * maxSteeringAngle;
    }

    private void Steering()
    {
        float adjustedSpeedFactor = Mathf.InverseLerp(20, maxForwardSpeed, currentSpeed);
        float adjustedTurnAngle = targetSteerAngle * (1 - adjustedSpeedFactor);
        currentSteerAngle = Mathf.Lerp(currentSteerAngle, adjustedTurnAngle, Time.deltaTime * steeringSpeed);

        frontLeftWheelCollider.steerAngle = currentSteerAngle;
        frontRightWheelCollider.steerAngle = currentSteerAngle;

        UpdateWheel(frontLeftWheelCollider, frontLeftWheelMesh);
        UpdateWheel(frontRightWheelCollider, frontRightWheelMesh);
        UpdateWheel(rearLeftWheelCollider, rearLeftWheelMesh);
        UpdateWheel(rearRightWheelCollider, rearRightWheelMesh);
    }

    private void Slowdown()
    {
        if (vehicleRB != null)
        {
            if (currentAccelerationValue == 0 && currentBrakeValue == 0 && currentHandbrakeValue == 0)
            {
                vehicleRB.linearVelocity = Vector3.Lerp(vehicleRB.linearVelocity, Vector3.zero, Time.deltaTime * decelerationFactor);
            }
        }
    }
    void OnDownShift()
    {
        switch (currentGear)
        {
            case Gearbox.Reverse:
                // cant go any lower;
                break;

            case Gearbox.Neutral:
                currentGear--;
                break;

            case Gearbox.Drive:
                currentGear--;
                break;
        }
    }

    void OnUpShift()
    {
        switch (currentGear)
        {
            case Gearbox.Reverse:
                currentGear++;
                break;

            case Gearbox.Neutral:
                currentGear++;
                break;

            case Gearbox.Drive:
                // cant go any higher;
                break;
        }
    }

    private void FixedUpdate()
    {
        Acceleration();

        Breaking();

        Hardbraking();

        Steering();

        Slowdown();

        RotateSteeringWheel();

        if (
                Mathf.Abs(frontLeftWheelCollider.rpm) < stopThreshold &&
                Mathf.Abs(frontRightWheelCollider.rpm) < stopThreshold &&
                Mathf.Abs(rearLeftWheelCollider.rpm) < stopThreshold &&
                Mathf.Abs(rearRightWheelCollider.rpm) < stopThreshold
            )
        {
            stationary = true;
        }
        else
        {
            stationary = false;
        }

        if (vehicleRB != null)
        {
            currentSpeed = Vector3.Dot(vehicleRB.gameObject.transform.forward, vehicleRB.linearVelocity);
            currentSpeed *= 3.6f;
        }

        FrontLeftWheelRPM = frontLeftWheelCollider.rpm;
        FrontRightWheelRPM = frontRightWheelCollider.rpm;
        RearLeftWheelRPM = rearLeftWheelCollider.rpm;
        RearRightWheelRPM = rearRightWheelCollider.rpm;
    }

    private void UpdateWheel(WheelCollider col, Transform mesh)
    {
        col.GetWorldPose(out Vector3 position, out Quaternion rotation);
        mesh.SetPositionAndRotation(position, rotation);
    }

    private void RotateSteeringWheel()
    {
        // this function is for rotating the steering wheel mesh if you have one
    }

    public bool InAir()
    {
        foreach (WheelCollider wheel in allWheelColliders)
        {
            if (wheel.GetGroundHit(out _))
            {
                return false;
            }
        }
        return true;
    }
}
