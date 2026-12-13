using UnityEngine;

public class WallFader : MonoBehaviour
{
    [Tooltip("Reference to the custom see-through material.")]
    [SerializeField] Material m_TransparentMaterial;

    MeshRenderer[] m_WallMeshRenderers;
    Material[] m_WallMaterials;

    bool m_WallFaded;

    void Awake()
    {
        m_WallMeshRenderers = GetComponentsInChildren<MeshRenderer>();
        int obstacleCount = m_WallMeshRenderers.Length;

        m_WallMaterials = new Material[obstacleCount];
        for (int i = 0; i < obstacleCount; i++)
            m_WallMaterials[i] = m_WallMeshRenderers[i].sharedMaterial;
    }

    public void SetFade(bool wallFaded)
    {
        if (m_WallFaded != wallFaded)
        {
            m_WallFaded = wallFaded;

            for (int i = 0; i < m_WallMeshRenderers.Length; i++)
                m_WallMeshRenderers[i].sharedMaterial = wallFaded ? m_TransparentMaterial : m_WallMaterials[i];
        }
    }
}