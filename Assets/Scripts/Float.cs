using UnityEngine;

public class BoatFloat : MonoBehaviour
{
    public Rigidbody rb;
    public float floatForce = 9.81f;

    void FixedUpdate()
    {
        rb.AddForce(Vector3.up * floatForce, ForceMode.Acceleration);
    }
}



