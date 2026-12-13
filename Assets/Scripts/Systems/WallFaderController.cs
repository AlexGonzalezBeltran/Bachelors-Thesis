using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class WallFaderController : MonoBehaviour
{
    [Header("Occlusion Fading Properties")]
    [Tooltip("Layers that will be treated for fading process.")]
    [SerializeField] LayerMask m_WallLayers;

    [Tooltip("Offset distance from the player pivot to target its center on the Y axis.")]
    [SerializeField] float m_PlayerHeightExtent = 0.35f;
    [Tooltip("Cast radius.")]
    [SerializeField] float m_PlayerRadius = 0.03f;

    Camera m_Camera;

    PlayerHub m_PlayerInstance;

    readonly HashSet<WallFader> m_FadedWalls = new ();
    readonly HashSet<WallFader> m_DetectedWalls = new ();
    readonly RaycastHit[] m_WallsHitBuffer = new RaycastHit[4];

    void Awake()
    {
        m_Camera = GetComponent<Camera>();
    }

    void Start()
    {
        m_PlayerInstance = PlayerHub.Instance;
    }

    void LateUpdate()
    {
        if (m_PlayerInstance != null)
        {
            Vector3 playerPos = m_PlayerInstance.transform.position + new Vector3(0f, m_PlayerHeightExtent, 0f);
            Vector3 playerViewportPos = m_Camera.WorldToViewportPoint(playerPos);

            Ray playerRay = m_Camera.ViewportPointToRay(playerViewportPos);
            float rayDistance = Vector3.Distance(playerRay.origin, playerPos);

            m_DetectedWalls.Clear();

            int obstaclesCount = Physics.SphereCastNonAlloc(playerRay, m_PlayerRadius, m_WallsHitBuffer, rayDistance, m_WallLayers);
            for (int i = 0; i < obstaclesCount; i++)
            {
                WallFader obstacle = m_WallsHitBuffer[i].collider.GetComponentInParent<WallFader>();
                if (obstacle != null)
                {
                    m_DetectedWalls.Add(obstacle);
                    obstacle.SetFade(true);
                }
            }

            foreach (WallFader obstacle in m_FadedWalls)
            {
                if (!m_DetectedWalls.Contains(obstacle))
                    obstacle.SetFade(false);
            }

            m_FadedWalls.Clear();

            foreach (WallFader obstacle in m_DetectedWalls)
                m_FadedWalls.Add(obstacle);
        }
    }
}