using UnityEngine;

public class BoatSteering : MonoBehaviour
{
    [Header("Steering Setup")]
    public Transform wheelTransform;        // Drag in: Steering > Cylinder
    public Rigidbody boatRigidbody;         // Drag in: Fisher_Boat
    public float steeringTorque = 500f;     // Adjust for sensitivity

    [Header("Steering Clamp")]
    public float maxWheelAngle = 45f;       // Limit range for realism

    void FixedUpdate()
    {
        // Get current local Z angle
        float zAngle = wheelTransform.localEulerAngles.y;

        // Convert 0–360 to -180 to +180
        //if (zAngle > 180f) zAngle -= 360f;
        zAngle -= 360f;

        // Clamp to max wheel angle
        zAngle = Mathf.Clamp(zAngle, -maxWheelAngle, maxWheelAngle);

        // Invert angle to match intuitive left/right turning
        float normalizedSteer = Mathf.Clamp(-zAngle / maxWheelAngle, -1f, 1f);

        // Apply torque to turn the boat
        Vector3 torque = Vector3.up * normalizedSteer * steeringTorque;
        boatRigidbody.AddTorque(torque, ForceMode.Force);
    }
}

