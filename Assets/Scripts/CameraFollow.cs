using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // drag your Player object here
    public Vector3 offset = new Vector3(0f, 3f, -6f); // camera distance
    public float smoothSpeed = 0.125f; // smaller = smoother follow

    void LateUpdate()
    {
        if (player == null) return;

        // Desired position relative to player
        Vector3 desiredPosition = player.position + offset;

        // Smooth transition instead of instant snap
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Apply position
        transform.position = smoothedPosition;

        // Make camera look at the player
        transform.LookAt(player);
    }
}
