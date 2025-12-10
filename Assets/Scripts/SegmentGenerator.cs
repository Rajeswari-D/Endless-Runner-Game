using UnityEngine;
using System.Collections;

public class SegmentGenerator : MonoBehaviour
{
    public GameObject[] segment;   // Array of segment prefabs
    [SerializeField] int zPos = 90;
    [SerializeField] int segmentNum;

    void Start()
    {
        StartCoroutine(SegmentGen());  // Start infinite spawning
    }

    IEnumerator SegmentGen()
    {
        while (true) // Infinite loop
        {
            // Pick a random segment
            segmentNum = Random.Range(0, segment.Length);

            // Spawn it at the next position
            Instantiate(segment[segmentNum], new Vector3(0, 0, zPos), Quaternion.identity);

            // Move spawn position forward
            zPos += 90;

            // Wait before spawning next
            yield return new WaitForSeconds(3f);
        }
    }
}
