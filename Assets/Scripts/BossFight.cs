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

    //Phase Two varibles 
    [SerializeField, Range(0f, 1f)] private float phaseTwoHealthThreshold = 0.5f;
    //Spear placement one on head two on shoulders 
    [SerializeField, Min(0f)] private float overheadSpearHeight = 3f;
    [SerializeField, Min(0f)] private float shoulderSpearHeight = 1.8f;
    [SerializeField, Min(0f)] private float overheadSpearSpacing = 0.8f;
    [SerializeField, Min(0f)] private float shoulderSpearSpacing = 1f;
    //Spear attack varibles
    [SerializeField, Min(0.1f)] private float spearSpeed = 18f;
    [SerializeField, Min(0.1f)] private float spearMaxDistance = 30f;
    [SerializeField, Min(0f)] private float spearWavePause = 1.5f;

    [SerializeField] private Material bloodMaterial;
    private NavMeshAgent navMeshAgent;
    private EnemyHealth enemyHealth;
    private GameObject weaponObject;
    private GameObject spearTemplate;
    private Collider weaponCollider;
    private Vector3 startingPosition;
    private float normalSpeed;
    private Coroutine dashRoutine;
    private bool phaseTwoStarted;

    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();

        // gets health for boss phase change
        enemyHealth = GetComponent<EnemyHealth>();


        EnemyMovement regularMovement = GetComponent<EnemyMovement>();
        if (regularMovement != null)
        {
            regularMovement.enabled = false;
        }
        //Saved this for the start of the second phase 
        startingPosition = transform.position;
        normalSpeed = navMeshAgent.speed;
        navMeshAgent.updateRotation = false;
        
        //Finds the weapon coilder and disables it when need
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
        
        //Looks for spear for the object with summon tag
        GameObject[] summonObjects = GameObject.FindGameObjectsWithTag("Summon");
        foreach (GameObject summonObject in summonObjects)
        {
            if (summonObject.name.Contains("Spear"))
            {
                spearTemplate = summonObject;
                spearTemplate.SetActive(false);
                break;
            }
        }


        dashRoutine = StartCoroutine(DashLoop());
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }
        // Keep looking at player 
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

        if (!phaseTwoStarted && enemyHealth.HealthPercent <= phaseTwoHealthThreshold)
        {
            StartPhaseTwo();
        }
    }

    private IEnumerator DashLoop()
    { 
        //dash toawrd player with sword then roll back to original spot
        while (player != null && !phaseTwoStarted)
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

    private void StartPhaseTwo()
    {   
        // Start the second phase of the boss fight
        //and disable the dash routine and start the spear phase
        phaseTwoStarted = true;

        if (dashRoutine != null)
        {
            StopCoroutine(dashRoutine);
        }

        SetWeaponColliderEnabled(false);
        StartCoroutine(TransitionToSpearPhase());
    }

    private IEnumerator TransitionToSpearPhase()
    {
        navMeshAgent.isStopped = false;
        navMeshAgent.speed = normalSpeed;
        yield return MoveTo(startingPosition);

        navMeshAgent.isStopped = true;
        yield return new WaitForSeconds(3f);

        navMeshAgent.isStopped = false;
        yield return SpearPhase();
    }

    private IEnumerator SpearPhase()
    {
        while (player != null)
        {   
            //make an array of spear objects
            GameObject[] spears = SpawnSpears();

            for (int i = 0; i < spears.Length; i++)
            {
                StartCoroutine(LaunchSpear(spears[i]));
                yield return new WaitForSeconds(0.5f);
            }

            yield return new WaitForSeconds(spearWavePause);
        }
    }

    private GameObject[] SpawnSpears()
    {
        //Get positon for spears, it hovers over the soilder 
        Vector3 right = transform.right;
        Vector3 headPosition = transform.position + Vector3.up * overheadSpearHeight;
        Vector3 shoulderPosition = transform.position + Vector3.up * shoulderSpearHeight;

        Vector3[] positions =
        {
            headPosition - right * overheadSpearSpacing,
            headPosition,
            headPosition + right * overheadSpearSpacing,
            shoulderPosition - right * shoulderSpearSpacing,
            shoulderPosition + right * shoulderSpearSpacing
        };

        GameObject[] spears = new GameObject[positions.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            //interate between the positions and spawn the spears
            spears[i] = Instantiate(spearTemplate, positions[i], transform.rotation, null);
            spears[i].SetActive(true);

            if (bloodMaterial != null)
            {
                foreach (Renderer spearRenderer in spears[i].GetComponentsInChildren<Renderer>(true))
                {
                    spearRenderer.sharedMaterial = bloodMaterial;
                }
            }
        }

        return spears;
    }

    private IEnumerator LaunchSpear(GameObject spear)
    {

        Vector3 target = player.position;
        Vector3 direction = (target - spear.transform.position).normalized;
        if (direction.sqrMagnitude < 0.001f)
        {
            Destroy(spear);
            yield break;
        }
        // Set the spear's tag and rotation to point towards the player
        spear.tag = "Weapon";
        spear.transform.rotation =
            Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);
        
        //make sure the spear has a collider and rigidbody for physics interactions
        Collider spearCollider = spear.GetComponent<Collider>();
        if (spearCollider == null)
        {
            CapsuleCollider capsule = spear.AddComponent<CapsuleCollider>();
            capsule.direction = 2;
            capsule.radius = 0.15f;
            capsule.height = 1f;
            spearCollider = capsule;
        }
        spearCollider.isTrigger = true;

        Rigidbody spearBody = spear.GetComponent<Rigidbody>();
        if (spearBody == null)
        {
            spearBody = spear.AddComponent<Rigidbody>();
        }
        spearBody.isKinematic = true;
        spearBody.useGravity = false;

        float distanceTravelled = 0f;
        while (distanceTravelled < spearMaxDistance)
        {
            float step = spearSpeed * Time.fixedDeltaTime;
            spearBody.MovePosition(spearBody.position + direction * step);
            distanceTravelled += step;
            yield return new WaitForFixedUpdate();
        }

        Destroy(spear);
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