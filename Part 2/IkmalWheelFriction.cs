using UnityEngine;

public class IkmalWheelFriction : MonoBehaviour
{
    [Header("Kemal References")]
    public KemalCarControllerAutomatic kemalCarControllerAutomatic;

    WheelFrictionCurve fLWSidewaysFriction;
    WheelFrictionCurve fRWSidewaysFriction;
    WheelFrictionCurve rLWSidewaysFriction;
    WheelFrictionCurve rRWSidewaysFriction;

    WheelFrictionCurve fLWForwardFriction;
    WheelFrictionCurve fRWForwardFriction;
    WheelFrictionCurve rLWForwardFriction;
    WheelFrictionCurve rRWForwardFriction;

    private void Start()
    {
        if (kemalCarControllerAutomatic != null)
        {
            ForwardFriction();
            SideWayFriction();
        }
        else
        {
            Debug.LogWarning("KemalWheelFriction is missing kemalCarController. Ignore it or attach one if you want to have friction controls.");
        }
    }

    private void ForwardFriction()
    {
        fLWForwardFriction = new WheelFrictionCurve
        {
            extremumSlip = kemalCarControllerAutomatic.frontLeftWheelCollider.forwardFriction.extremumSlip,
            extremumValue = kemalCarControllerAutomatic.frontLeftWheelCollider.forwardFriction.extremumValue,
            asymptoteSlip = kemalCarControllerAutomatic.frontLeftWheelCollider.forwardFriction.asymptoteSlip,
            asymptoteValue = kemalCarControllerAutomatic.frontLeftWheelCollider.forwardFriction.asymptoteValue,
            stiffness = kemalCarControllerAutomatic.frontLeftWheelCollider.forwardFriction.stiffness
        };

        fRWForwardFriction = new WheelFrictionCurve
        {
            extremumSlip = kemalCarControllerAutomatic.frontRightWheelCollider.forwardFriction.extremumSlip,
            extremumValue = kemalCarControllerAutomatic.frontRightWheelCollider.forwardFriction.extremumValue,
            asymptoteSlip = kemalCarControllerAutomatic.frontRightWheelCollider.forwardFriction.asymptoteSlip,
            asymptoteValue = kemalCarControllerAutomatic.frontRightWheelCollider.forwardFriction.asymptoteValue,
            stiffness = kemalCarControllerAutomatic.frontRightWheelCollider.forwardFriction.stiffness
        };

        rLWForwardFriction = new WheelFrictionCurve
        {
            extremumSlip = kemalCarControllerAutomatic.rearLeftWheelCollider.forwardFriction.extremumSlip,
            extremumValue = kemalCarControllerAutomatic.rearLeftWheelCollider.forwardFriction.extremumValue,
            asymptoteSlip = kemalCarControllerAutomatic.rearLeftWheelCollider.forwardFriction.asymptoteSlip,
            asymptoteValue = kemalCarControllerAutomatic.rearLeftWheelCollider.forwardFriction.asymptoteValue,
            stiffness = kemalCarControllerAutomatic.rearLeftWheelCollider.forwardFriction.stiffness
        };

        rRWForwardFriction = new WheelFrictionCurve
        {
            extremumSlip = kemalCarControllerAutomatic.rearRightWheelCollider.forwardFriction.extremumSlip,
            extremumValue = kemalCarControllerAutomatic.rearRightWheelCollider.forwardFriction.extremumValue,
            asymptoteSlip = kemalCarControllerAutomatic.rearRightWheelCollider.forwardFriction.asymptoteSlip,
            asymptoteValue = kemalCarControllerAutomatic.rearRightWheelCollider.forwardFriction.asymptoteValue,
            stiffness = kemalCarControllerAutomatic.rearRightWheelCollider.forwardFriction.stiffness
        };
    }

    private void SideWayFriction()
    {
        fLWSidewaysFriction = new WheelFrictionCurve
        {
            extremumSlip = kemalCarControllerAutomatic.frontLeftWheelCollider.sidewaysFriction.extremumSlip,
            extremumValue = kemalCarControllerAutomatic.frontLeftWheelCollider.sidewaysFriction.extremumValue,
            asymptoteSlip = kemalCarControllerAutomatic.frontLeftWheelCollider.sidewaysFriction.asymptoteSlip,
            asymptoteValue = kemalCarControllerAutomatic.frontLeftWheelCollider.sidewaysFriction.asymptoteValue,
            stiffness = kemalCarControllerAutomatic.frontLeftWheelCollider.sidewaysFriction.stiffness
        };
        fRWSidewaysFriction = new WheelFrictionCurve
        {
            extremumSlip = kemalCarControllerAutomatic.frontRightWheelCollider.sidewaysFriction.extremumSlip,
            extremumValue = kemalCarControllerAutomatic.frontRightWheelCollider.sidewaysFriction.extremumValue,
            asymptoteSlip = kemalCarControllerAutomatic.frontRightWheelCollider.sidewaysFriction.asymptoteSlip,
            asymptoteValue = kemalCarControllerAutomatic.frontRightWheelCollider.sidewaysFriction.asymptoteValue,
            stiffness = kemalCarControllerAutomatic.frontRightWheelCollider.sidewaysFriction.stiffness
        };
        rLWSidewaysFriction = new WheelFrictionCurve
        {
            extremumSlip = kemalCarControllerAutomatic.rearLeftWheelCollider.sidewaysFriction.extremumSlip,
            extremumValue = kemalCarControllerAutomatic.rearLeftWheelCollider.sidewaysFriction.extremumValue,
            asymptoteSlip = kemalCarControllerAutomatic.rearLeftWheelCollider.sidewaysFriction.asymptoteSlip,
            asymptoteValue = kemalCarControllerAutomatic.rearLeftWheelCollider.sidewaysFriction.asymptoteValue,
            stiffness = kemalCarControllerAutomatic.rearLeftWheelCollider.sidewaysFriction.stiffness
        };
        rRWSidewaysFriction = new WheelFrictionCurve
        {
            extremumSlip = kemalCarControllerAutomatic.rearRightWheelCollider.sidewaysFriction.extremumSlip,
            extremumValue = kemalCarControllerAutomatic.rearRightWheelCollider.sidewaysFriction.extremumValue,
            asymptoteSlip = kemalCarControllerAutomatic.rearRightWheelCollider.sidewaysFriction.asymptoteSlip,
            asymptoteValue = kemalCarControllerAutomatic.rearRightWheelCollider.sidewaysFriction.asymptoteValue,
            stiffness = kemalCarControllerAutomatic.rearRightWheelCollider.sidewaysFriction.stiffness
        };
    }

    public void StartDrifting(float currentHandBrakeValue)
    {
        if (kemalCarControllerAutomatic != null)
        {
            rLWSidewaysFriction.extremumSlip = 3f * currentHandBrakeValue;
            rRWSidewaysFriction.extremumSlip = 3f * currentHandBrakeValue;
            rLWSidewaysFriction.extremumValue = 0.7f * currentHandBrakeValue;
            rRWSidewaysFriction.extremumValue = 0.7f * currentHandBrakeValue;

            kemalCarControllerAutomatic.rearLeftWheelCollider.sidewaysFriction = rLWSidewaysFriction;
            kemalCarControllerAutomatic.rearRightWheelCollider.sidewaysFriction = rRWSidewaysFriction;
        }
    }

    public void StopDrifting()
    {
        if (kemalCarControllerAutomatic != null)
        {
            rLWSidewaysFriction.extremumSlip = 0.2f;
            rRWSidewaysFriction.extremumSlip = 0.2f;
            rLWSidewaysFriction.extremumValue = 1f;
            rRWSidewaysFriction.extremumValue = 1f;

            kemalCarControllerAutomatic.rearLeftWheelCollider.sidewaysFriction = rLWSidewaysFriction;
            kemalCarControllerAutomatic.rearRightWheelCollider.sidewaysFriction = rRWSidewaysFriction;
        }
    }
}
