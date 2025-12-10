using UnityEngine;

public class DistanceTracker : MonoBehaviour
{
    private float startZ;
    private PlayerMovement playerMovement;
    private float nextSpeedIncreaseAt = 100f;

    void Start()
    {
        startZ = transform.position.z;
        playerMovement = GetComponent<PlayerMovement>();
        MasterInfo.distanceRun = 0; // start at 0
    }

    void Update()
    {
        // Calculate distance
        float distance = transform.position.z - startZ;
        if (distance < 0) distance = 0; // safety check

        // Update MasterInfo
        MasterInfo.distanceRun = Mathf.FloorToInt(distance);

        // Increase speed every 100m
        if (distance >= nextSpeedIncreaseAt)
        {
            playerMovement.playerSpeed += 1f;
            nextSpeedIncreaseAt += 100f;
        }
    }
}
