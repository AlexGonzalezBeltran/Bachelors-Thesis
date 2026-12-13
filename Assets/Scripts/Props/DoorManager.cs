using System.Collections;
using UnityEngine;

public class DoorManager : MonoBehaviour
{
    [Header("Door References")]
    [Tooltip("The Transform pivot from which the door will rotate.")]
    [SerializeField] Transform m_DoorHinge;

    [Header("Rotation Properties")]
    [Tooltip("The rotation range varies from -value to value.")]
    [SerializeField] float m_OpenThreshold;
    [Tooltip("The door's rotation speed at opening and closing.")]
    [SerializeField] float m_RotationSpeed;

    Quaternion m_ClosedRotation;
    Quaternion m_DesiredRotation;

    void Awake()
    {
        m_ClosedRotation = m_DoorHinge.localRotation;
        m_DesiredRotation = m_ClosedRotation;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Vector3 directionToPlayer = other.transform.position - transform.position;
            directionToPlayer.y = 0;

            float dotProduct = Vector3.Dot(transform.forward, directionToPlayer.normalized);

            float angleSign = dotProduct > 0f ? -1f : 1f;
            m_DesiredRotation = m_ClosedRotation * Quaternion.Euler(0f, m_OpenThreshold * angleSign, 0f);

            StartCoroutine(RotateDoorCoroutine());
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            m_DesiredRotation = m_ClosedRotation;

            StartCoroutine(RotateDoorCoroutine());
        }
    }

    IEnumerator RotateDoorCoroutine()
    {
        while (Quaternion.Angle(m_DoorHinge.localRotation, m_DesiredRotation) > 0.1f)
        {
            m_DoorHinge.localRotation = Quaternion.Slerp(m_DoorHinge.localRotation, m_DesiredRotation, Time.deltaTime * m_RotationSpeed);

            yield return null;
        }

        m_DoorHinge.localRotation = m_DesiredRotation;
    }
}