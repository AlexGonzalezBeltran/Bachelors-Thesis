using UnityEngine;
using TMPro;

public class UpdateLootUI : MonoBehaviour
{
    TextMeshProUGUI m_LootTextMeshPro;

    PlayerHub m_PlayerInstance;

    [SerializeField] GameObject m_RemainingLootText;
    [SerializeField] GameObject m_VictoryAvailableText;

    void Start()
    {
        m_LootTextMeshPro = GetComponent<TextMeshProUGUI>();

        m_PlayerInstance = PlayerHub.Instance;
    }

    public void ShowLoot()
    {
        if (m_PlayerInstance.Loot >= 5)
        {
            m_VictoryAvailableText.SetActive(true);
            m_RemainingLootText.SetActive(false);
        }
        else
            m_LootTextMeshPro.text = (5 - m_PlayerInstance.Loot).ToString();
    }
}