using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    public float jumpForce = 5f;

    private Rigidbody rb;
    private bool hasJumped = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !hasJumped)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            hasJumped = true; // bloqueia duplo salto
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // quando toca em qualquer coisa, assume que é chão
        hasJumped = false;
    }
}
