using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float offsetX = 4f;
    public float offsetY = 2f;
    public float offsetZ = -10f;

    void LateUpdate()
    {
        if (player != null)
        {
            transform.position = new Vector3(
                player.position.x + offsetX,
                player.position.y + offsetY,
                offsetZ
            );
        }
    }
}