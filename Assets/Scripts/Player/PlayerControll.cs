using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float jumpForce = 7f;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // garantir que não roda
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Movimento lateral (A/D)
        float moveX = Input.GetAxis("Horizontal");

        // Movimento frente / trás (W/S)
        float moveZ = Input.GetAxis("Vertical");

        rb.linearVelocity = new Vector3(
            moveX * moveSpeed,
            rb.linearVelocity.y,
            moveZ * moveSpeed
        );

        // Salto com espaço
if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
{
    rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    isGrounded = false;
}

    }

    void OnCollisionStay(Collision collision)
    {
        // se estiver em contacto com qualquer plataforma
        if (collision.gameObject.CompareTag("Plataforma"))
        {
            isGrounded = true;
        }
    }
}
