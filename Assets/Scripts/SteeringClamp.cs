using UnityEngine;

public class SteeringClamp : MonoBehaviour
{
    public float minZ = -45f;
    public float maxZ = 45f;

    void LateUpdate()
    {
        Vector3 angles = transform.localEulerAngles;

        // Convert 0–360 to -180 to 180
        //if (angles.y > 180f) angles.y -= 360f;
        angles.y -= 360f;

        angles.y = Mathf.Clamp(angles.y, minZ, maxZ);

        // Reset other axes to 0 to prevent wobble
        angles.x = 0f;
        angles.z = 0f;

        transform.localEulerAngles = angles;
    }
}



