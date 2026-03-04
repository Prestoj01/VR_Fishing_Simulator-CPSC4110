using UnityEngine;

public class SteeringWheel : MonoBehaviour
{
    public Transform boat;
    public float maxTurnAngle = 90f;
    public float turnSpeed = 100f;

    void FixedUpdate()
    {
        float wheelAngle = transform.localEulerAngles.y;
        if (wheelAngle > 180) wheelAngle -= 360;

        float steerPercent = Mathf.Clamp(wheelAngle / maxTurnAngle, -1f, 1f);
        boat.Rotate(Vector3.up, steerPercent * turnSpeed * Time.deltaTime);
    }
}

