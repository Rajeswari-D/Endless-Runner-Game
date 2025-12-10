using UnityEngine;

public class CollectableRotate : MonoBehaviour
{
    [SerializeField] float rotateSpeed = 2;

    void Update()
    {
        transform.Rotate(0, rotateSpeed, 0, Space.World);
    }
}
