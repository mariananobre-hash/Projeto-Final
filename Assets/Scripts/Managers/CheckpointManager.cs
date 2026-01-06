using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager instance;
    private Vector3 checkpoint;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void SetCheckpoint(Vector3 pos)
    {
        checkpoint = pos;
    }

    public void Voltar(GameObject player)
    {
        player.transform.position = checkpoint;
        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
    }
}
