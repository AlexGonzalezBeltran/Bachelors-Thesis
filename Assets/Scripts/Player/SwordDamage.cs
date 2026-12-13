using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class SwordDamage : MonoBehaviour
{
    [SerializeField] LayerMask m_SwordLayer;

    PlayerMovement m_SwordMovement;

    void Start()
    {
        m_SwordMovement = GetComponent<PlayerMovement>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (((m_SwordLayer.value & (1 << collision.GetContact(0).thisCollider.gameObject.layer)) != 0) &&
            collision.gameObject.TryGetComponent<HealthSystem>(out HealthSystem damageable))
        {
            float damage = m_SwordMovement.SwordAngularVelocity;
            damageable.Damage(damage);
        }
    }
}