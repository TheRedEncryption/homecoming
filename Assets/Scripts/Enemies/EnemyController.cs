using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState 
{
    Patrolling,
    Following,
    Stunned
}

public class EnemyController : MonoBehaviour
{
    private Animator animator;

    [Header("Refernces")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] patrolPoints;

    [Header("Settings")]
    [SerializeField] private float patrolWaitTime = 2f;
    [SerializeField] private float stopAtDistance = 0.5f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float losePlayerTime = 3f;
    [SerializeField] private float stunnedTime = 5f;


    private NavMeshAgent _agent;
    private float originalSpeed;
    private int _currentPatrolIndex;
    private bool _isWaiting;
    private EnemyState _state = EnemyState.Patrolling;
    private float _timeSinceLostPlayer;
    private float _stunTime = 0f;
    private float baseAggressionSpeed;
    private float baseDetectionRange;
    private float baseViewAngle;
    private float baseLosePlayerTime;

    private void Awake()
    {

        _agent = GetComponent<NavMeshAgent>();

        originalSpeed = _agent.speed;

        _agent.speed = originalSpeed *
            EnemySlow.GlobalSpeedMultiplier;

        UpdateEnemySpeed();

        baseAggressionSpeed = _agent.speed;
        baseDetectionRange = detectionRange;
        baseViewAngle = viewAngle;
        baseLosePlayerTime = losePlayerTime;

        UpdateEnemyAggression();
    }

    public void UpdateEnemyAggression()
    {
        float multiplier =
            EnemyAggression.AggressionMultiplier;

        _agent.speed = baseAggressionSpeed * multiplier;

        detectionRange = baseDetectionRange * multiplier;

        viewAngle = Mathf.Min(
            baseViewAngle * multiplier, 360f);

        losePlayerTime = baseLosePlayerTime * multiplier;

        Debug.Log("Enemy Aggression Updated!");
    }

    private void Start()
    {
        GoToNextPatrolPoint();
        animator = GetComponent<Animator>();

        animator.SetBool("IsPatroling", true);
    }

    public void UpdateEnemySpeed()
    {
        if (_agent == null) return;

        _agent.speed = originalSpeed *
            EnemySlow.GlobalSpeedMultiplier;
    }

    private void Update()
    {
        
        var distsnceToPlayer = Vector3.Distance(transform.position, player.position);

        switch (_state)
        {
            case EnemyState.Patrolling:
                Patrol();
                if (distsnceToPlayer <= detectionRange && CanSeePlayer())
                {
                    animator.SetBool("IsFollowing", true);

                    _state = EnemyState.Following;
                }
                else
                {
                    animator.SetBool("IsFollowing", false);
                }

                break;

            case EnemyState.Following:
                FollowPlayer();
                if (!CanSeePlayer())
                {
                    _timeSinceLostPlayer += Time.deltaTime;
                    if (_timeSinceLostPlayer >= losePlayerTime)
                    {
                        animator.SetBool("IsPatroling", true); 

                        _state = EnemyState.Patrolling;
                        GoToClosestPatrolPoint();
                    }
                }
                else
                {
                    _timeSinceLostPlayer = 0f;
                    animator.SetBool("IsPatroling", false);
                }

                break;
            
            case EnemyState.Stunned:
                Debug.Log("STUN: " + _stunTime);
                if (_stunTime < 0f)
                {
                    _state = EnemyState.Patrolling;
                    _agent.speed = originalSpeed
                        * EnemySlow.GlobalSpeedMultiplier
                        * EnemyAggression.AggressionMultiplier;
                }
                else
                {
                    _stunTime -= Time.deltaTime;
                }
                break;
        }

        
    }

    public void GetStunned()
    {
        _stunTime = stunnedTime;
        _state = EnemyState.Stunned;
        _agent.speed = 0f;
    }

    private void FollowPlayer()
    {
        _agent.SetDestination(player.position);
    }

    private void Patrol()
    {
        if (_isWaiting) return;
        if (!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }
    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        _agent.isStopped = true;

        animator.SetBool("IsPatroling", false);
        animator.SetBool("IsIdle", true);

        yield return new WaitForSeconds(patrolWaitTime);

        animator.SetBool("IsIdle", false);

        _isWaiting = false;
        GoToNextPatrolPoint();
        _agent.isStopped = false;

        animator.SetBool("IsPatroling", true);
    }

    private void GoToClosestPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        var closestIndex = 0;
        var closestDistance = float.MaxValue;

        for (var i = 0; i < patrolPoints.Length; i++)
        {
            var distance = Vector3.Distance(transform.position, patrolPoints[i].position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        _currentPatrolIndex = closestIndex;
        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
    }
    private void GoToNextPatrolPoint() 
    {
        if (patrolPoints.Length == 0) return;

        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
        _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length;
    }

    private bool CanSeePlayer()
    {
        return IsFacingPlayer() && HasClearPathToPlayer();
    }

    private bool IsFacingPlayer()
    {
        var dirToPlayer = (player.position - transform.position).normalized;
        var angle = Vector3.Angle(transform.forward, dirToPlayer);
        return angle <= viewAngle / 2f;
    }

    private bool HasClearPathToPlayer()
    {
        var dirToPlayer = player.position - transform.position;
        if (Physics.Raycast(transform.position, dirToPlayer.normalized, out RaycastHit hit, dirToPlayer.magnitude))
        {
            return hit.transform == player;
        }

        return true;
    }
}
