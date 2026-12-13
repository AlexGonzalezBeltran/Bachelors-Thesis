using UnityEngine;
using UnityEngine.Events;

public class HealthSystem : MonoBehaviour
{
    public float Health
    {
        get => m_CurrentHealth;
        private set
        {
            bool isDamaged = value < m_CurrentHealth;
            m_CurrentHealth = Mathf.Clamp(value, 0, m_MaxHealth);

            if (m_CurrentHealth <= 0)
                Died?.Invoke();
            else
            {
                if (isDamaged)
                    Damaged?.Invoke(m_CurrentHealth);
                else
                    Healed?.Invoke(m_CurrentHealth);
            }
        }
    }

    public float MaxHealth => m_MaxHealth;

    public UnityEvent<float> Damaged;
    public UnityEvent<float> Healed;
    public UnityEvent Died;

    [Tooltip("The maximum health points for this entity.")]
    [SerializeField] float m_MaxHealth = 100;

    float m_CurrentHealth;

    void Awake()
    {
        m_CurrentHealth = m_MaxHealth;
    }

    public void Damage(float damage) => Health -= damage;

    public void Heal(float heal) => Health += heal;

    public void Kill() => Health = 0;
}