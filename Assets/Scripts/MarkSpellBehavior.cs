using System.Collections;
using UnityEngine;

public class MarkSpellBehavior : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float projectileSpeed = 18f;
    [SerializeField, Min(0.1f)] private float maxRange = 35f;
    [SerializeField, Min(0.1f)] private float stunDuration = 4f;
    [SerializeField, Min(0.1f)] private float heldScale = 0.75f;
    [SerializeField, Min(0.1f)] private float projectileScale = 0.4f;
    [SerializeField, Min(0f)] private float launchOffset = 0.6f;

    private bool launched;

    public float HeldScale => heldScale;

    private void Awake()
    {
        foreach (Collider projectileCollider in GetComponentsInChildren<Collider>())
        {
            projectileCollider.enabled = false;
        }
    }

    public bool Launch(Transform launchPoint, Camera aimingCamera, BatMovement bat)
    {
        if (!bat.CanAcceptMark)
        {
            Debug.LogWarning("The bat is busy and cannot accept another Mark target yet.", this);
            return false;
        }
        //Uses Ray casting to find target 
        Transform owner = launchPoint.root;
        Ray aimRay = aimingCamera.ScreenPointToRay(Input.mousePosition);
        Vector3 aimPoint = aimRay.GetPoint(maxRange);
        if (Physics.Raycast(
            aimRay,
            out RaycastHit aimHit,
            maxRange,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide))
        {
            aimPoint = aimHit.point;
        }

        Vector3 direction = (aimPoint - launchPoint.position).normalized;
        if (direction.sqrMagnitude < 0.001f)
        {
            direction = aimingCamera.transform.forward.normalized;
        }

        transform.SetParent(null, true);
        transform.position = launchPoint.position + direction * launchOffset;
        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        transform.localScale = Vector3.one * projectileScale;

        launched = true;
        StartCoroutine(ProjectileRoutine(direction, owner, bat));
        return true;
    }
    //run activey to when projectile is launched 
    private IEnumerator ProjectileRoutine(Vector3 direction, Transform owner, BatMovement bat)
    {
        float distanceTravelled = 0f;
        
        while (distanceTravelled < maxRange)
        {    
            //moves it bit by bit and checks if it hits anything
            float stepDistance = Mathf.Min(projectileSpeed * Time.deltaTime, maxRange - distanceTravelled);
            Ray projectileRay = new Ray(transform.position, direction);
            if (Physics.Raycast(
                projectileRay,
                out RaycastHit hit,
                stepDistance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Collide))
            {   //whatever the mark hits,check if it is an enemny
                if (!IsOwnedCollider(hit.collider, owner))
                {
                    EnemyMovement enemy = hit.collider.GetComponentInParent<EnemyMovement>();
                    if (enemy != null)
                    {  //set bat to attack enemny
                        if (!bat.TryAttack(enemy, stunDuration, DestroyAfterStun))
                        {  
                            Destroy(gameObject);
                            yield break;
                        }
                        //this causes the mark to stick to the enemny 
                        transform.SetParent(hit.collider.transform, true);
                        transform.position = hit.point + hit.normal * (projectileScale * 0.25f);
                        yield break;
                    }
                    //if it hit naything else it'll just disspear
                    if (!hit.collider.isTrigger)
                    {
                        Destroy(gameObject);
                        yield break;
                    }
                }
            }
            //Keep distanace, and once max distance stop
            transform.position += direction * stepDistance;
            distanceTravelled += stepDistance;
            yield return null;
        }
        // Once distance travelled exceeds max range, destroy the projectile
        Destroy(gameObject);
    }

    private bool IsOwnedCollider(Collider hitCollider, Transform owner)
    {
        Transform hitTransform = hitCollider.transform;
        return (owner != null && (hitTransform == owner || hitTransform.IsChildOf(owner))) ||
            hitTransform == transform || hitTransform.IsChildOf(transform);
    }

    private void DestroyAfterStun()
    {
        StartCoroutine(DestroyAfterStunRoutine());
    }

    private IEnumerator DestroyAfterStunRoutine()
    {
        yield return new WaitForSeconds(stunDuration);
        Destroy(gameObject);
    }
}
