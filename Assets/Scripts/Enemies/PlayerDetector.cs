using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
public class PlayerDetector : MonoBehaviour
{
    [Header("Field of View General Properties")]
    [Tooltip("Trigger Collider representing the enemy field of view.")]
    [SerializeField] CapsuleCollider m_FieldOfView;

    [Tooltip("Vertical distance from the ground to the enemy eyes position.")]
    [SerializeField] float m_EyeHeight = 1f;

    [SerializeField] float m_PlayerHeight = 0.65f;

    [Tooltip("The GamObjects belonging to the selected Layers will be available to be detected by the enemy.")]
    [SerializeField] LayerMask m_DetectableLayers;

    [SerializeField] Animator m_EnemyAnimator;

    EnemyMovement m_Movement;

    void Awake()
    {
        m_Movement = GetComponent<EnemyMovement>();
        m_Movement.enabled = false;
    }

    void OnTriggerStay(Collider other)
    {
        if (other.GetComponentInParent<PlayerHub>() != null)
        {
            if (PlayerInLineOfSight(other))
                BeginChase();
        }
    }

    bool PlayerInLineOfSight(Collider other)
    {
        Vector3 eyePos = transform.position + Vector3.up * m_EyeHeight;
        Vector3 targetPos = other.transform.position + Vector3.up * m_PlayerHeight;
        Vector3 sightDir = targetPos - eyePos;
        float distance = sightDir.magnitude;

        if (Physics.Raycast(eyePos, sightDir.normalized, out RaycastHit targetHit, distance, m_DetectableLayers, QueryTriggerInteraction.Ignore))
            return targetHit.transform.GetComponentInParent<PlayerHub>() != null;

        return false;
    }

    void BeginChase()
    {
        m_EnemyAnimator.SetBool("IsWaiting", false);
        m_FieldOfView.enabled = false;
        m_Movement.enabled = true;

        enabled = false;
    }
}