using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider), typeof(HealthSystem))]
public class BreakableObject : MonoBehaviour
{
    [Header("At Destroy Time Properties")]
    [Tooltip("Dispersion force applied to the pieces at breaking.")]
    [SerializeField] float m_ExplosionForce;
    [Tooltip("Radius of the explosion force applied to the pieces.")]
    [SerializeField] float m_ExplosionRadius;

    [Header("Cleanup Settings")]
    [Tooltip("The time in seconds before the object's pieces desappear.")]
    [SerializeField] float m_ScrapLifetime;

    Rigidbody m_BreakableRigidbody;
    Rigidbody[] m_ScrapRigidbodies;
    Collider m_BreakableCollider;
    Collider[] m_ScrapColliders;

    void Awake()
    {
        m_BreakableRigidbody = GetComponent<Rigidbody>();
        m_BreakableCollider = GetComponent<Collider>();

        Rigidbody[] allObjectRigibodies = GetComponentsInChildren<Rigidbody>(true);
        Collider[] allObjectColliders = GetComponentsInChildren<Collider>(true);

        m_ScrapRigidbodies = System.Array.FindAll(allObjectRigibodies, rb => rb != m_BreakableRigidbody);
        m_ScrapColliders = System.Array.FindAll(allObjectColliders, c  => c != m_BreakableCollider);
    }

    void Start()
    {
        m_BreakableCollider.enabled = false;
        m_BreakableRigidbody.isKinematic = true;

        for (int i = 0; i < m_ScrapColliders.Length; i++)
            m_ScrapColliders[i].enabled = true;

        for (int i = 0; i < m_ScrapRigidbodies.Length; i++)
        {
            Rigidbody pieceRigidbody = m_ScrapRigidbodies[i];
            pieceRigidbody.isKinematic = false;
            pieceRigidbody.AddExplosionForce(m_ExplosionForce, transform.position, m_ExplosionRadius);
        }

        StartCoroutine(CleanupCoroutine());
    }

    IEnumerator CleanupCoroutine()
    {
        yield return new WaitForSeconds(m_ScrapLifetime);

        Destroy(gameObject);
    }
}