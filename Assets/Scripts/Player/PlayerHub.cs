using UnityEngine;
using UnityEngine.Events;

public class PlayerHub : MonoBehaviour
{
    public static PlayerHub Instance { get; private set; }

    public int Loot
    {
        get => m_Loot;
        set
        {
            m_Loot = value;
            UpdateLoot?.Invoke();
        }
    }

    public UnityEvent UpdateLoot;

    int m_Loot;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
        {
            Instance = this;
            m_Loot = 0;
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}