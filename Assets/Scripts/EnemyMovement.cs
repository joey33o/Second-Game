using System.Collections; // for the random timig for attack 
using UnityEngine;
using Unity.SceneManagement;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{ 
    public Transform Player;
    public float turnSpeed = 5f;
    public float sightRange = 30f;
    public float chaseRange = 20f;
    public float attackRange = 3f; // ~10 feet
    public float attackCooldown = 5f; // Matched to your 2.73s combo animation
    public int choiceWeight = 1; // Weight for the random attack choice
    public int dodgeDirection; // used to decide which direction to dodge in the dodge function L/R
    private NavMeshAgent navMeshAgent;
    private Rigidbody enemyRigidbody;
    private Animator animator;
    private GameObject weaponObject;
    private float nextAttackTime = 0f;
    private float nextPathUpdateTime = 0f;
    private bool dodgeDestinationChosen;
    private Vector3 dodgeDestination;
    private float stunnedUntilTime;
    private Coroutine knockbackRoutine;

    void Start()
    {
       if





        navMeshAgent = GetComponent<NavMeshAgent>();
        enemyRigidbody = GetComponent<Rigidbody>();
        if (navMeshAgent != null)
        {
            navMeshAgent.stoppingDistance = attackRange * 0.8f; // Stops cleanly inside attackRange
        }

        if (navMeshAgent != null && enemyRigidbody != null)
        {
            enemyRigidbody.isKinematic = true;
        }
        // navMeshAgent.updateRotation = false; //without it the enemy looks opposite direction of the player when moving

        animator = GetComponentInChildren<Animator>(); // used to make the enemny have animations

        foreach (Transform child in GetComponentsInChildren<Transform>(true)) //Finds weapon and diables it until needed
        {
            if (child.CompareTag("Weapon"))
            {
                weaponObject = child.gameObject;
                weaponObject.SetActive(false);
                break;
            }
        }

       StartCoroutine(GenerateRandomRoutine()); 


    }
       
       IEnumerator GenerateRandomRoutine(){

        while (true) {
            choiceWeight = Random.Range(1, 4); // Generates a random number between 1 and 3
            dodgeDestinationChosen = false; // Choose a fresh side for each behavior interval.
            yield return new WaitForSeconds(3f); // Wait for 3 second before generating the next random number
        }

       }




    void Update()
    {
        if (knockbackRoutine != null)
        {
            return;
        }

        if (Time.time < stunnedUntilTime)
        {
            StopMoving();
            return;
        }

        if (Player == null) return;

        //check distance to player
        float distance = Vector3.Distance(transform.position, Player.position);

        // Choose a new dodge direction the next time dodging is selected.
        if (distance > sightRange || (choiceWeight != 3 && choiceWeight != 1)) // If player is out of sight range or not chasing/dodging
        {
            dodgeDestinationChosen = false;
        }

        if (distance <= sightRange) // If player is within sight range
        {
            LookAtPlayer();
            AttackStrat(distance);
            switch (choiceWeight)
            {
                case 1:
                    Dodge();
                    break;
                case 2:
                    ChasePlayer();
                    break;
                case 3:
                    Dodge();
                    break;
            }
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
    //Stun for certain tiem, when bat hits
    public void StunFor(float duration)
    {
        if (duration <= 0f)
        {
            return;
        }

        stunnedUntilTime = Mathf.Max(stunnedUntilTime, Time.time + duration);
        StopMoving();
    }

    public void KnockBack(Vector3 direction, float force, float stunDuration)
    {
        if (enemyRigidbody == null)
        {
            Debug.LogError("Enemy needs a Rigidbody for shield knockback.", this);
            return;
        }

        if (stunDuration <= 0f || knockbackRoutine != null)
        {
            return;
        }

        knockbackRoutine = StartCoroutine(
            KnockbackRoutine(direction, force, stunDuration));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction, float force, float stunDuration)
    {
        Vector3 startingPosition = transform.position;
        bool pauseAgent = navMeshAgent != null &&
            navMeshAgent.enabled &&
            navMeshAgent.isOnNavMesh;
        bool wasKinematic = enemyRigidbody.isKinematic;

        if (pauseAgent)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.enabled = false;
        }

        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
        }

        enemyRigidbody.isKinematic = false;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f)
        {
            direction = transform.forward;
        }

        enemyRigidbody.AddForce(direction.normalized * force, ForceMode.Impulse);
        stunnedUntilTime = Mathf.Max(stunnedUntilTime, Time.time + stunDuration);

        yield return new WaitForSeconds(stunDuration);

        enemyRigidbody.linearVelocity = Vector3.zero;
        enemyRigidbody.angularVelocity = Vector3.zero;
        enemyRigidbody.isKinematic = wasKinematic;

        if (pauseAgent)
        {
            Vector3 recoveryPosition;
            if (!NavMesh.SamplePosition(
                transform.position,
                out NavMeshHit navHit,
                3f,
                navMeshAgent.areaMask))
            {
                recoveryPosition = startingPosition;
            }
            else
            {
                recoveryPosition = navHit.position;
            }

            enemyRigidbody.position = recoveryPosition;
            navMeshAgent.enabled = true;
            if (!navMeshAgent.Warp(recoveryPosition))
            {
                Debug.LogWarning("Enemy NavMeshAgent could not return to the recovery position.", this);
            }
        }

        knockbackRoutine = null;
    }


/////////////////////////
/// Helper Functions/////
/////////////////////////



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
            ChasePlayer();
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

    void ChasePlayer()
    {

        navMeshAgent.isStopped = false;
        if (Time.time >= nextPathUpdateTime)// Update NavMesh path 5 times per second instead of every single frame
            {
                navMeshAgent.SetDestination(Player.position);
                nextPathUpdateTime = Time.time + 0.2f;
            }
    }  

    void Dodge()
    {
        navMeshAgent.isStopped = false;

        if (!dodgeDestinationChosen)
        {
            // Random.Range's integer maximum is exclusive: this selects -1 or 1.
            dodgeDirection = Random.Range(0, 2) == 0 ? -1 : 1;

            Vector3 toPlayer = Player.position - transform.position;
            toPlayer.y = 0f;

            // Cross with world up to get a horizontal direction perpendicular to the player.
            Vector3 right = toPlayer.sqrMagnitude > 0.001f
                ? Vector3.Cross(Vector3.up, toPlayer.normalized).normalized
                : transform.right;

            dodgeDestination = transform.position + right * dodgeDirection * 5f;
            dodgeDestinationChosen = true;
        }

        if (Time.time >= nextPathUpdateTime)
        {
            navMeshAgent.SetDestination(dodgeDestination);
            nextPathUpdateTime = Time.time + 0.2f;
        }
    } 

}
