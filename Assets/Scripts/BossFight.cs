using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BossFight : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField, Min(0.1f)] private float dashSpeed = 12f;
    [SerializeField, Min(0f)] private float attackStopDistance = 1.5f;
    [SerializeField, Min(0.1f)] private float waitBeforeNextDash = 1.5f;
    [SerializeField, Min(0f)] private float turnSpeed = 5f;

    private NavMeshAgent navMeshAgent;
    private GameObject weaponObject;
    private Collider weaponCollider;
    private Vector3 startingPosition;
    private float normalSpeed;

    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();

        if (navMeshAgent == null || player == null)
        {
            Debug.LogError("BossFight needs a NavMeshAgent and an assigned player.", this);
            enabled = false;
            return;
        }

        EnemyMovement regularMovement = GetComponent<EnemyMovement>();
        if (regularMovement != null)
        {
            regularMovement.enabled = false;
        }

        startingPosition = transform.position;
        normalSpeed = navMeshAgent.speed;
        navMeshAgent.updateRotation = false;

        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child.CompareTag("Weapon"))
            {
                weaponObject = child.gameObject;
                weaponCollider = child.GetComponent<Collider>();
                if (weaponCollider == null)
                {
                    weaponCollider = child.GetComponentInChildren<Collider>(true);
                }

                SetWeaponColliderEnabled(false);
                break;
            }
        }

        if (weaponObject == null || weaponCollider == null)
        {
            Debug.LogWarning("Boss needs a child tagged Weapon with a collider to damage the player.", this);
        }
        else if (!weaponCollider.isTrigger)
        {
            Debug.LogWarning("Set the boss Weapon collider to Is Trigger to damage the player.", this);
        }

        StartCoroutine(DashLoop());
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRotation,
                turnSpeed * Time.deltaTime);
        }
    }

    private IEnumerator DashLoop()
    {
        while (player != null)
        {
            navMeshAgent.isStopped = false;
            navMeshAgent.speed = dashSpeed;

            Vector3 directionToPlayer = player.position - transform.position;
            directionToPlayer.y = 0f;
            Vector3 attackPosition = player.position -
                directionToPlayer.normalized * attackStopDistance;

            SetWeaponColliderEnabled(true);

            yield return MoveTo(attackPosition);

            SetWeaponColliderEnabled(false);

            yield return MoveTo(startingPosition);

            navMeshAgent.speed = normalSpeed;
            navMeshAgent.isStopped = true;
            yield return new WaitForSeconds(waitBeforeNextDash);
        }
    }

    private IEnumerator MoveTo(Vector3 destination)
    {
        if (!navMeshAgent.SetDestination(destination))
        {
            Debug.LogWarning("Boss could not find a path to its dash destination.", this);
            yield break;
        }

        while (navMeshAgent.pathPending ||
               (navMeshAgent.hasPath &&
                navMeshAgent.remainingDistance > navMeshAgent.stoppingDistance))
        {
            yield return null;
        }
    }

    private void SetWeaponColliderEnabled(bool isEnabled)
    {
        if (weaponCollider != null)
        {
            weaponCollider.enabled = isEnabled;
        }
    }
}