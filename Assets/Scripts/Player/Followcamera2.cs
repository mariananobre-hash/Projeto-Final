using UnityEngine;

public class Followcamera : MonoBehaviour
{
    public Transform target;              // Player
    public Vector3 offset = new Vector3(0, 5, -6);
    public float smoothSpeed = 8f;

    void LateUpdate()
    {
        if (target == null)
            return;

        // Seguir o player
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        // Olhar sempre para o player
        transform.LookAt(target);
    }
}
