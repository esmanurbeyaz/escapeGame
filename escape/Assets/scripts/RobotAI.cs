using UnityEngine;
using UnityEngine.AI;

public class RobotAI : MonoBehaviour
{
    public Transform player;

    public float wanderRadius = 10f;
    public float wanderWaitTime = 3f;
    public float chaseDistance = 8f;

    public float damageDistance = 1f;
    public float damageCooldown = 3f;

    private NavMeshAgent agent;
    private Animator animator;
    private float timer;
    private float lastDamageTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        timer = wanderWaitTime;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= chaseDistance)
        {
            ChasePlayer();
        }
        else
        {
            Wander();
        }

        if (distance <= damageDistance)
        {
            DamagePlayer();
        }

        UpdateAnimation();
    }

    void ChasePlayer()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    void Wander()
    {
        agent.isStopped = false;

        timer += Time.deltaTime;

        if (timer >= wanderWaitTime)
        {
            Vector3 newPosition = GetRandomNavMeshPosition(transform.position, wanderRadius);
            agent.SetDestination(newPosition);
            timer = 0f;
        }
    }

    Vector3 GetRandomNavMeshPosition(Vector3 origin, float distance)
    {
        Vector3 randomDirection = Random.insideUnitSphere * distance;
        randomDirection += origin;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomDirection, out hit, distance, NavMesh.AllAreas))
        {
            return hit.position;
        }

        return origin;
    }

    void UpdateAnimation()
    {
        if (animator == null) return;

        float speed = agent.velocity.magnitude;

        animator.SetFloat("Speed", speed);
        animator.SetFloat("MotionSpeed", speed);
        animator.SetBool("Grounded", true);
    }

    void DamagePlayer()
    {
        if (Time.time >= lastDamageTime + damageCooldown)
        {
            ItemCollector collector = player.GetComponent<ItemCollector>();

            if (collector != null)
            {
                collector.CanAzalt(1);
            }

            lastDamageTime = Time.time;
        }
    }
}