using System.Collections;
using UnityEngine;

public class ChestOpener : MonoBehaviour
{
    [Header("Chest Pieces Settings")]
    [Tooltip("Transform reference of the chest lid.")]
    [SerializeField] Transform m_LidTransform;

    [Header("Opening Properties")]
    [Tooltip("Lid Euler rotation when the chest is opened.")]
    [SerializeField] Vector3 m_EulerOpenedRotation;
    [Tooltip("Seconds required for the chest to be fully opened.")]
    [SerializeField] float m_OpeningSpeed;

    PlayerHub m_PlayerInstance;

    bool m_IsOpened;
    Quaternion m_ClosedRotation;
    Quaternion m_OpenedRotation;

    void Awake()
    {
        m_ClosedRotation = m_LidTransform.localRotation;
        m_OpenedRotation = m_ClosedRotation * Quaternion.Euler(m_EulerOpenedRotation);
    }

    void Start()
    {
        m_PlayerInstance = PlayerHub.Instance;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!m_IsOpened && other.CompareTag("Player"))
        {
            m_IsOpened = true;
            m_PlayerInstance.Loot++;

            StartCoroutine(OpenLidCoroutine());
        }
    }

    IEnumerator OpenLidCoroutine()
    {
        while (Quaternion.Angle(m_LidTransform.localRotation, m_OpenedRotation) > 0.1f)
        {
            m_LidTransform.localRotation = Quaternion.Slerp(m_LidTransform.localRotation, m_OpenedRotation, Time.deltaTime * m_OpeningSpeed);

            yield return null;
        }

        m_LidTransform.localRotation = m_OpenedRotation;
    }
}