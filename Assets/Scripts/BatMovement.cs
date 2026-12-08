using System;
using UnityEngine;

public class BatMovement : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject bloodDropPrefab;
    [SerializeField] private Vector3 followOffset = new Vector3(1.5f, 1.8f, -1.5f);
    [SerializeField, Min(0.01f)] private float smoothTime = 0.25f;
    [SerializeField] private float hoverHeight = 0.2f;
    [SerializeField] private float hoverSpeed = 2f;
    [SerializeField] private float turnSpeed = 6f;
    [SerializeField, Min(0.1f)] private float bloodDropDistance = 2f;
    [SerializeField, Min(0.1f)] private float attackSpeed = 12f;
    [SerializeField, Min(0.1f)] private float returnSpeed = 10f;
    [SerializeField, Min(0.1f)] private float attackDistance = 1.2f;
    [SerializeField, Min(0f)] private float attackHeight = 1f;

    private MovementState movementState;
    private Vector3 followVelocity;
    private Vector3 bloodDropPosition;
    private EnemyMovement attackTarget;
    private float attackStunDuration;
    private Action stunAppliedCallback;

    private enum MovementState
    {
        Following,
        FlyingToTarget,
        FlyingToBloodDrop,
        Returning
    }

    public bool CanAcceptMark => movementState == MovementState.Following;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            TryDropBlood();
        }

        if (player == null)
        {
            return;
        }

        switch (movementState)
        {
            case MovementState.Following:
                FollowPlayer();
                break;
            case MovementState.FlyingToTarget:
                FlyToTarget();
                break;
            case MovementState.FlyingToBloodDrop:
                FlyToBloodDrop();
                break;
            case MovementState.Returning:
                ReturnToPlayer();
                break;
        }
    }

    public bool TryAttack(EnemyMovement target, float stunDuration, Action onStunApplied)
    {
        if (!CanAcceptMark || target == null)
        {
            return false;
        }

        attackTarget = target;
        attackStunDuration = stunDuration;
        stunAppliedCallback = onStunApplied;
        followVelocity = Vector3.zero;
        movementState = MovementState.FlyingToTarget;
        return true;
    }

    private void TryDropBlood()
    {
        if (player == null)
        {
            Debug.LogError("Assign the player Transform to BatMovement.", this);
            return;
        }

        if (bloodDropPrefab == null)
        {
            Debug.LogError("Assign a blood drop prefab to BatMovement.", this);
            return;
        }

        if (movementState != MovementState.Following)
        {
            Debug.LogWarning("The bat is busy and cannot drop blood yet.", this);
            return;
        }

        Vector3 pointInFrontOfPlayer = player.position + player.forward * bloodDropDistance;
        Ray groundRay = new Ray(pointInFrontOfPlayer + Vector3.up * 5f, Vector3.down);
        if (!Physics.Raycast(
            groundRay,
            out RaycastHit groundHit,
            10f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            Debug.LogWarning("The bat could not find ground for the blood drop.", this);
            return;
        }

        bloodDropPosition = groundHit.point;
        followVelocity = Vector3.zero;
        movementState = MovementState.FlyingToBloodDrop;
    }

    private void FollowPlayer()
    {
        Vector3 targetPosition = GetFollowPosition();
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref followVelocity,
            smoothTime);
        FacePosition(targetPosition);
    }

    private void FlyToTarget()
    {
        if (attackTarget == null)
        {
            BeginReturning();
            return;
        }

        Vector3 targetPosition = attackTarget.transform.position + Vector3.up * attackHeight;
        MoveTowards(targetPosition, attackSpeed);

        if (Vector3.Distance(transform.position, targetPosition) <= attackDistance)
        {
            attackTarget.StunFor(attackStunDuration);
            if (stunAppliedCallback != null)
            {
                stunAppliedCallback.Invoke();
            }
            BeginReturning();
        }
    }

    private void FlyToBloodDrop()
    {
        MoveTowards(bloodDropPosition, attackSpeed);

        if (Vector3.Distance(transform.position, bloodDropPosition) <= 0.1f)
        {
            Instantiate(bloodDropPrefab, bloodDropPosition, Quaternion.identity);
            movementState = MovementState.Returning;
            followVelocity = Vector3.zero;
        }
    }

    private void ReturnToPlayer()
    {
        Vector3 targetPosition = GetFollowPosition();
        MoveTowards(targetPosition, returnSpeed);

        if (Vector3.Distance(transform.position, targetPosition) <= 0.1f)
        {
            movementState = MovementState.Following;
            followVelocity = Vector3.zero;
        }
    }

    private Vector3 GetFollowPosition()
    {
        Vector3 targetPosition = player.TransformPoint(followOffset);
        targetPosition += Vector3.up * (Mathf.Sin(Time.time * hoverSpeed) * hoverHeight);
        return targetPosition;
    }

    private void MoveTowards(Vector3 targetPosition, float speed)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime);
        FacePosition(targetPosition);
    }

    private void FacePosition(Vector3 targetPosition)
    {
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

    private void BeginReturning()
    {
        attackTarget = null;
        stunAppliedCallback = null;
        movementState = MovementState.Returning;
    }
}
