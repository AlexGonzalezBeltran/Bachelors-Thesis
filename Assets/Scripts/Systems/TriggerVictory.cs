using UnityEngine;

public class TriggerVictory : MonoBehaviour
{
    [SerializeField] int m_RequiredLoot = 5;

    [SerializeField] GameObject m_GameOverUI;
    [SerializeField] GameObject m_VictoryTextUI;

    PlayerHub m_PlayerInstance;

    void Start()
    {
        m_PlayerInstance = PlayerHub.Instance;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && m_PlayerInstance.Loot >= m_RequiredLoot)
            Victory();
    }

    void Victory()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        m_GameOverUI.SetActive(true);
        m_VictoryTextUI.SetActive(true);

        Time.timeScale = 0f;
    }
}