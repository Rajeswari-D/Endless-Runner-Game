using UnityEngine;

public class CollectGem : MonoBehaviour
{
    [SerializeField] AudioSource gemFX;

    private void OnTriggerEnter(Collider other)
    {
        gemFX.Play();
        MasterInfo.gemCount += 1;
        this.gameObject.SetActive(false);
    }

}
