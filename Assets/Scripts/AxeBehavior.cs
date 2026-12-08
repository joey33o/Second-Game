using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AxeBehavior : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    [SerializeField, Min(0.1f)] private float swingDuration = 0.35f; // Duration of the swing animation in seconds
    [SerializeField, Min(0f)] private float forwardDistance = 0.35f;
    [SerializeField, Min(0f)] private float downDistance = 0.25f;
    [SerializeField] private Vector3 rotationOffset = new Vector3(45f, 0f, 0f);

    private Collider hitbox;
    private bool swinging;
    private readonly HashSet<EnemyHealth> enemiesHit = new HashSet<EnemyHealth>();

    private void Start()
    {
        hitbox = GetComponent<Collider>();

        if (hitbox == null)
        {
            Debug.LogError("AxeBehavior needs a Collider on the same object.", this);
            enabled = false;
            return;
        }

        hitbox.enabled = false;
    }

    //Swings the axe
    public void Swing()
    {
        if (!swinging)
        {   
            // Start the swing coroutine to animate the axe swing
            StartCoroutine(SwingRoutine());
        }
    }

    private IEnumerator SwingRoutine()
    {
        swinging = true;
        enemiesHit.Clear();
        Transform handTransform = transform.parent;
        if (handTransform == null)
        {
            Debug.LogError("The axe needs a parent Transform to define its swing direction.", this);
            swinging = false;
            yield break;
        }

        Vector3 restPosition = transform.localPosition;
        Quaternion restRotation = transform.localRotation;
        //To make it swing in the right direction
        Vector3 forwardOffset = handTransform.InverseTransformDirection(transform.root.forward) * forwardDistance;
        Vector3 downOffset = handTransform.InverseTransformDirection(transform.root.up) * downDistance;
        Vector3 attackPosition = restPosition + forwardOffset - downOffset;
        Quaternion attackRotation = restRotation * Quaternion.Euler(rotationOffset);
        float halfDuration = swingDuration / 2f;

        hitbox.enabled = true;
        yield return MoveToPose(restPosition, attackPosition, restRotation, attackRotation, halfDuration);
        yield return MoveToPose(attackPosition, restPosition, attackRotation, restRotation, halfDuration);
        
        transform.localPosition = restPosition;
        transform.localRotation = restRotation;
        hitbox.enabled = false;
        swinging = false;
    }


   
    private IEnumerator MoveToPose(
        Vector3 startPosition,
        Vector3 endPosition,
        Quaternion startRotation,
        Quaternion endRotation,
        float duration)
    {
        float elapsed = 0f;
         
         //keep going until time is up 
        while (elapsed < duration)
        {

            elapsed += Time.deltaTime;//timing based on seconds 
            //Calculate how far along the swing is based on time and duration
            //it uses Mathf.SmoothStep to create a smooth transition (slow,fast,then slow)
            //Mathf.clamp is there so ti doesn't go over the limit
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            transform.localPosition = Vector3.Lerp(startPosition, endPosition, t);
            transform.localRotation = Quaternion.Slerp(startRotation, endRotation, t);
            yield return null;
        }
    }



    private void OnTriggerStay(Collider other)
    {
        EnemyHealth health = other.GetComponentInParent<EnemyHealth>();

        if (health != null && enemiesHit.Add(health))
        {
            health.TakeDamage(damage);
        }
    }
}
