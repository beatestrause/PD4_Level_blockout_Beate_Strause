
using UnityEngine;

public class MovingPlatformPlayer : MonoBehaviour
{
    private Transform originalParent;
    private Transform currentPlatform;
    private Collider currentTrigger;

    private void Start()
    {
        originalParent = transform.parent;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.isTrigger)
            return;

        MovingPlatform platform =
            other.GetComponentInParent<MovingPlatform>();

        if (platform == null)
            return;

        currentPlatform = platform.transform;
        currentTrigger = other;

        // Attach player to moving platform
        transform.SetParent(currentPlatform, true);

        Debug.Log("PLAYER ATTACHED TO PLATFORM");
    }

    private void OnTriggerExit(Collider other)
    {
        if (other != currentTrigger)
            return;

        // Detach player when leaving platform
        transform.SetParent(originalParent, true);

        currentPlatform = null;
        currentTrigger = null;

        Debug.Log("PLAYER DETACHED FROM PLATFORM");
    }

    private void OnDisable()
    {
        if (currentPlatform != null)
        {
            transform.SetParent(originalParent, true);
            currentPlatform = null;
            currentTrigger = null;
        }
    }
}
