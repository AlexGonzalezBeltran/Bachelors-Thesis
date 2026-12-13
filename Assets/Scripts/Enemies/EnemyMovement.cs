using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] LayerMask m_PlayerLayer;

    [SerializeField] Animator m_EnemyAnimator;

    [SerializeField] Collider m_EnemyCollider;

    [Tooltip("Time in seconds between enemy path recalculations.")]
    [SerializeField] float m_ChaseFrequency = 0.45f;

    [SerializeField] float m_DazeTime = 2f;

    [SerializeField] float m_KnockbackValue = 1f;

    [SerializeField] float m_EnemyDamage = 25f;

    int m_DazedStateHash;
    int m_DeadStateHash;

    Rigidbody m_EnemyRigidbody;
    NavMeshAgent m_EnemyNavMeshAgent;
    float m_ChaseTimer;

    PlayerHub m_PlayerInstance;

    bool m_IsDazed;

    void Awake()
    {
        m_EnemyRigidbody = GetComponent<Rigidbody>();
        m_EnemyNavMeshAgent = GetComponent<NavMeshAgent>();

        m_DazedStateHash = Animator.StringToHash("IsDazed");
        m_DeadStateHash = Animator.StringToHash("IsDead");
    }

    void Start()
    {
        m_PlayerInstance = PlayerHub.Instance;

        m_ChaseTimer = Random.Range(0f, m_ChaseFrequency);
    }

    void Update()
    {
        if (m_PlayerInstance != null && !m_IsDazed)
        {
            m_ChaseTimer -= Time.deltaTime;
            if (m_ChaseTimer < 0f)
            {
                m_EnemyNavMeshAgent.SetDestination(m_PlayerInstance.transform.position);
                m_ChaseTimer = m_ChaseFrequency;
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (((m_PlayerLayer.value & (1 << collision.GetContact(0).otherCollider.gameObject.layer)) != 0))
        {
            if (collision.gameObject.TryGetComponent<HealthSystem>(out HealthSystem player))
            {
                player.Damage(m_EnemyDamage);
            }
        }
    }

    public void GetDamaged(bool isDead)
    {
        StartCoroutine(GetDamagedCoroutine(isDead));
    }

    IEnumerator GetDamagedCoroutine(bool isDead)
    {
        m_IsDazed = true;
        m_EnemyNavMeshAgent.enabled = false;

        if (!isDead)
        {
            m_EnemyAnimator.SetBool(m_DazedStateHash, true);

            yield return new WaitForFixedUpdate();

            m_EnemyRigidbody.AddForce(m_KnockbackValue * -transform.forward, ForceMode.Acceleration);

            yield return new WaitForSeconds(m_DazeTime);

            m_EnemyAnimator.SetBool(m_DazedStateHash, false);

            m_EnemyNavMeshAgent.enabled = true;
            m_IsDazed = false;
        }
        else
        {
            Destroy(m_EnemyCollider);

            m_EnemyAnimator.SetBool(m_DeadStateHash, true);

            yield return new WaitForFixedUpdate();

            m_EnemyRigidbody.AddForce(m_KnockbackValue * -transform.forward, ForceMode.Acceleration);

            yield return new WaitForSeconds(m_DazeTime);

            Destroy(gameObject);
        }
    }
}