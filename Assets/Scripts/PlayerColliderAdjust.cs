using System.Collections;
using UnityEngine;

public class PlayerColliderAdjust : MonoBehaviour
{
    [Header("Main Colliders")]
    public CapsuleCollider capsuleCollider;
    public BoxCollider boxCollider;

    private float origCapHeight;
    private Vector3 origCapCenter;

    private Vector3 origBoxSize;
    private Vector3 origBoxCenter;

    private Coroutine resetCoroutine;

    void Awake()
    {
        if (capsuleCollider == null) capsuleCollider = GetComponent<CapsuleCollider>();
        if (boxCollider == null) boxCollider = GetComponent<BoxCollider>();

        if (capsuleCollider != null)
        {
            origCapHeight = capsuleCollider.height;
            origCapCenter = capsuleCollider.center;
        }

        if (boxCollider != null)
        {
            origBoxSize = boxCollider.size;
            origBoxCenter = boxCollider.center;
        }
    }

    public void StartSlide(float duration)
    {
        Shrink();

        if (resetCoroutine != null) StopCoroutine(resetCoroutine);
        resetCoroutine = StartCoroutine(ResetAfter(duration));
    }

    private void Shrink()
    {
        if (capsuleCollider != null)
        {
            capsuleCollider.height = origCapHeight * 0.5f;
            capsuleCollider.center = new Vector3(
                origCapCenter.x,
                origCapCenter.y - (origCapHeight * 0.25f),
                origCapCenter.z
            );
        }

        if (boxCollider != null)
        {
            boxCollider.size = new Vector3(
                origBoxSize.x,
                origBoxSize.y * 0.5f,
                origBoxSize.z
            );
            boxCollider.center = new Vector3(
                origBoxCenter.x,
                origBoxCenter.y - (origBoxSize.y * 0.25f),
                origBoxCenter.z
            );
        }
    }

    private IEnumerator ResetAfter(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (capsuleCollider != null)
        {
            capsuleCollider.height = origCapHeight;
            capsuleCollider.center = origCapCenter;
        }

        if (boxCollider != null)
        {
            boxCollider.size = origBoxSize;
            boxCollider.center = origBoxCenter;
        }

        resetCoroutine = null;
    }
}
