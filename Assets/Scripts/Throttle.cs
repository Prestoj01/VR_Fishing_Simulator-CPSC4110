using UnityEngine;

public class BoatThrottle : MonoBehaviour
{
    public Transform throttleHandle;    // drag your throttle here
    public Rigidbody boatRigidbody;     // drag the boat rigidbody
    public float maxForce = 1500f;

    private Vector3 forwardVec;

    void FixedUpdate()
    {
        forwardVec = -boatRigidbody.transform.right;
        float angle = throttleHandle.localEulerAngles.z;

        // Convert 0–360 to -180 to 180
        if (angle > 180f) angle -= 360f;

        // Normalize between 0 and 1 (0 = idle, 1 = full throttle)
        float throttlePercent = Mathf.InverseLerp(0f, 60f, angle);
        Vector3 force = forwardVec * throttlePercent * maxForce;

        boatRigidbody.AddForce(force);
    }
}


