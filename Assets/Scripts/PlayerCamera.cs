using UnityEngine;

public class FPSMovement : MonoBehaviour
{
    public float speed = 5f;           // Velocidad del movimiento
    public float sensitivity = 2f;     // Sensibilidad del mouse
    public float jumpForce = 5f;       // Fuerza del salto
    public Transform playerCamera;     // Referencia a la c�mara

    private Rigidbody rb;
    private float xRotation = 0f;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked; // Bloquear cursor al centro
    }

    void Update()
    {
        Move();
        Look();
        Jump();
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal"); // A/D o flechas
        float z = Input.GetAxis("Vertical");   // W/S o flechas

        Vector3 move = transform.right * x + transform.forward * z;
        Vector3 newVel = new Vector3(move.x * speed, rb.linearVelocity.y, move.z * speed);
        rb.linearVelocity = transform.TransformDirection(newVel);
    }

    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void Jump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
