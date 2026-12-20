using UnityEngine;

public class PlatformBehavior : MonoBehaviour
{
    [SerializeField] private GameObject platformPrefab;
    [SerializeField, Min(0f)] private float surfaceOffset = 0.05f;
    [SerializeField, Min(0.1f)] private float maxRange = 50f;

    public bool CreatePlatform(Camera aimingCamera)
    {
        if (platformPrefab == null)
        {
            Debug.LogError("Assign a platform prefab to PlatformBehavior.", this);
            return false;
        }

        if (aimingCamera == null)
        {
            Debug.LogError("Platform spell needs a camera.", this);
            return false;
        }

        Ray ray = aimingCamera.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            maxRange,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            Debug.LogWarning("The platform spell did not hit a surface.", this);
            return false;
        }

        Vector3 spawnPosition = hit.point + hit.normal * surfaceOffset;
        Instantiate(platformPrefab, spawnPosition, Quaternion.identity);
        return true;
    }
}
