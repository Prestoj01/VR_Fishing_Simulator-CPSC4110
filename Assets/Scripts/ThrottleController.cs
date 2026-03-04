using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ThrottleController : MonoBehaviour
{
    public Rigidbody boatRigidbody;
    public XRGrabInteractable grabInteractable;

    public float maxThrottleAngle = 45f;   // Max forward or backward angle
    public float maxSpeed = 20f;           // Total thrust power
    public float deadZone = 5f;            // Neutral range around 0

    void FixedUpdate()
    {
        if (!boatRigidbody || !grabInteractable)
        {
            Debug.LogWarning("ThrottleController: Missing references.");
            return;
        }

        // Read Z-axis rotation (adjust if needed)
        float angle = transform.localEulerAngles.z;
        if (angle > 180) angle -= 360;

        // Debugging
        Debug.Log("Throttle Angle: " + angle);

        if (Mathf.Abs(angle) < deadZone)
        {
            Debug.Log("In dead zone — no thrust");
            return;
        }

        // Map forward (positive) and backward (negative) movement
        float throttleInput = Mathf.Clamp(angle / maxThrottleAngle, -1f, 1f);
        Debug.Log("Throttle Input: " + throttleInput);

        Vector3 force = -boatRigidbody.transform.right * throttleInput * maxSpeed;
        boatRigidbody.AddForce(force, ForceMode.Acceleration);
    }
}




