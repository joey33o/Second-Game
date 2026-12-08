using UnityEngine;

public class BatMovement : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 followOffset = new Vector3(1.5f, 1.8f, -1.5f);
    [SerializeField, Min(0.01f)] private float smoothTime = 0.25f;
    [SerializeField] private float hoverHeight = 0.2f;
    [SerializeField] private float hoverSpeed = 2f;
    [SerializeField] private float turnSpeed = 6f;

    private Vector3 followVelocity;

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        Vector3 targetPosition = player.TransformPoint(followOffset);
        targetPosition += Vector3.up * (Mathf.Sin(Time.time * hoverSpeed) * hoverHeight);

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref followVelocity,
            smoothTime);

        Vector3 direction = targetPosition - transform.position;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime);
        }
    }
    
}
