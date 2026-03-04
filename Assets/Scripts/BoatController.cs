using UnityEngine;

public class BoatController : MonoBehaviour
{
    public float speed = 5f;
    public float turnSpeed = 50f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float moveInput = Input.GetAxis("Vertical");  // Forward/backward (W/S or joystick)
        float turnInput = Input.GetAxis("Horizontal"); // Left/right (A/D or joystick)

        Vector3 forwardMovement = transform.forward * moveInput * speed;
        rb.AddForce(forwardMovement, ForceMode.Force);

        Vector3 turn = Vector3.up * turnInput * turnSpeed * Time.deltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(turn));
    }
}

