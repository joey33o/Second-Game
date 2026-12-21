using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BossFight : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject dashHitbox;
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashTime = 0.5f;
    [SerializeField] private float stopShortDistance = 1.5f;
    [SerializeField] private float retreatDistance = 3f;
    [SerializeField] private float retreatTime = 0.35f;
    [SerializeField] private float waitBeforeNextDash = 1.5f;

    private NavMeshAgent agent;
    private float normalSpeed;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null || player == null)
        {
            Debug.LogError("Assign the player and make sure the boss has a NavMeshAgent.", this);
            enabled = false;
            return;
        }

        normalSpeed = agent.speed;

        if (dashHitbox != null)
            dashHitbox.SetActive(false);

        StartCoroutine(PhaseOne());
    }

    private IEnumerator PhaseOne()
    {
        while (true)
        {
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;

            Vector3 attackPoint =
                player.position - toPlayer.normalized * stopShortDistance;

            agent.isStopped = false;
            agent.speed = dashSpeed;
            agent.SetDestination(attackPoint);

            if (dashHitbox != null)
                dashHitbox.SetActive(true);

            yield return new WaitForSeconds(dashTime);

            if (dashHitbox != null)
                dashHitbox.SetActive(false);

            Vector3 awayFromPlayer = transform.position - player.position;
            awayFromPlayer.y = 0f;

            if (awayFromPlayer.sqrMagnitude < 0.001f)
                awayFromPlayer = -transform.forward;

            agent.SetDestination(
                transform.position + awayFromPlayer.normalized * retreatDistance);

            yield return new WaitForSeconds(retreatTime);

            agent.isStopped = true;
            agent.speed = normalSpeed;

            yield return new WaitForSeconds(waitBeforeNextDash);
        }
    }
}