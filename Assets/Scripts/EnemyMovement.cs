using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{ 
    public Transform Player;
    public float turnSpeed = 5f;
    public float sightRange = 30f;
    public float chaseRange = 20f;
    public float attackRange = 3f; // ~10 feet
    public float attackCooldown = 3f; // Matched to your 2.73s combo animation

    private NavMeshAgent navMeshAgent;
    private Animator animator;
    private GameObject weaponObject;
    private float nextAttackTime = 0f;
    private float nextPathUpdateTime = 0f;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.stoppingDistance = attackRange * 0.8f; // Stops cleanly inside attackRange
        // navMeshAgent.updateRotation = false; //without it the enemy looks opposite direction of the player when moving

        animator = GetComponentInChildren<Animator>();

        foreach (Transform child in GetComponentsInChildren<Transform>(true)) //Finds weapon and diables it until needed
        {
            if (child.CompareTag("Weapon"))
            {
                weaponObject = child.gameObject;
                weaponObject.SetActive(false);
                break;
            }
        }
    }

    void Update()
    {
        if (Player == null) return;

        //check distance to player
        float distance = Vector3.Distance(transform.position, Player.position);

        if (distance <= sightRange) // If player is within sight range
        {
            LookAtPlayer();
            AttackStrat(distance);
        }
        else
        {
            StopMoving();
        }

        // Drive Run/Idle animation strictly from actual movement speed
        if (animator != null)
        {
            bool isMoving = navMeshAgent.velocity.sqrMagnitude > 0.1f;
            animator.SetBool("IsWalking", isMoving);
        }
    }

    void LookAtPlayer()
    {
        Vector3 direction = (Player.position - transform.position).normalized;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
    }

    void AttackStrat(float distance)
    {
        if (distance <= attackRange) //Stopping to be ready for attack
        {
            StopMoving();

            if (weaponObject != null && !weaponObject.activeSelf) // Show weapon 
            {
                weaponObject.SetActive(true);
            }

            if (Time.time >= nextAttackTime) // Show animation and reset cooldown
            {
                if (animator != null) animator.SetTrigger("Attack");
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else if (distance <= chaseRange) // Chasing the player
        {
            navMeshAgent.isStopped = false;

            // Update NavMesh path 5 times per second instead of every single frame
            if (Time.time >= nextPathUpdateTime)
            {
                navMeshAgent.SetDestination(Player.position);
                nextPathUpdateTime = Time.time + 0.2f;
            }
        }
        else
        {
            StopMoving();
        }
    }

    void StopMoving()
    {
        if (!navMeshAgent.isStopped)
        {
            navMeshAgent.isStopped = true;
        }

        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
        }
    }
}
