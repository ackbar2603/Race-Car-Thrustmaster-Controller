using UnityEngine;

public class KemalWheelFriction : MonoBehaviour
{
    [Header("Kemal References")]
    public KemalCarController kemalCarController;

    // cache friction awal supaya bisa di-reset
    private WheelFrictionCurve baseRearForwardFriction;
    private WheelFrictionCurve baseRearSideFriction;

    private void Start()
    {
        if (kemalCarController != null)
        {
            // simpan friction default dari roda belakang
            baseRearForwardFriction = kemalCarController.rearLeftWheelCollider.forwardFriction;
            baseRearSideFriction = kemalCarController.rearLeftWheelCollider.sidewaysFriction;
        }
        else
        {
            Debug.LogWarning("KemalWheelFriction is missing kemalCarController!");
        }
    }

    /// <summary>
    /// Dipanggil dari CarController ketika handbrake ditekan
    /// </summary>
    public void ApplyHandbrake(float currentHandbrakeValue, DrivingType drivingType, float handBrakeForce)
    {
        if (kemalCarController == null) return;

        if (currentHandbrakeValue > 0f)
        {
            // brake torque logika sama dengan Hardbraking()
            switch (drivingType)
            {
                case DrivingType.FWD:
                case DrivingType.RWD:
                    kemalCarController.rearLeftWheelCollider.brakeTorque = currentHandbrakeValue * handBrakeForce;
                    kemalCarController.rearRightWheelCollider.brakeTorque = currentHandbrakeValue * handBrakeForce;
                    break;

                case DrivingType.AWD:
                    kemalCarController.rearLeftWheelCollider.brakeTorque = currentHandbrakeValue * handBrakeForce;
                    kemalCarController.rearRightWheelCollider.brakeTorque = currentHandbrakeValue * handBrakeForce;
                    kemalCarController.frontLeftWheelCollider.brakeTorque = currentHandbrakeValue * (handBrakeForce * 0.2f);
                    kemalCarController.frontRightWheelCollider.brakeTorque = currentHandbrakeValue * (handBrakeForce * 0.2f);
                    break;
            }

            // turunin grip ban belakang biar bisa drift
            SetRearFriction(0.6f); // multiplier stiffness
        }
        else
        {
            // reset lagi kalau handbrake dilepas
            ResetFriction();
        }
    }

    private void SetRearFriction(float stiffnessMultiplier)
    {
        WheelFrictionCurve fF = baseRearForwardFriction;
        WheelFrictionCurve sF = baseRearSideFriction;

        fF.stiffness *= stiffnessMultiplier;
        sF.stiffness *= stiffnessMultiplier;

        kemalCarController.rearLeftWheelCollider.forwardFriction = fF;
        kemalCarController.rearLeftWheelCollider.sidewaysFriction = sF;

        kemalCarController.rearRightWheelCollider.forwardFriction = fF;
        kemalCarController.rearRightWheelCollider.sidewaysFriction = sF;
    }

    private void ResetFriction()
    {
        kemalCarController.rearLeftWheelCollider.forwardFriction = baseRearForwardFriction;
        kemalCarController.rearLeftWheelCollider.sidewaysFriction = baseRearSideFriction;

        kemalCarController.rearRightWheelCollider.forwardFriction = baseRearForwardFriction;
        kemalCarController.rearRightWheelCollider.sidewaysFriction = baseRearSideFriction;
    }
}
