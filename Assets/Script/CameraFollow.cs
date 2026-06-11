using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform m_target;
    [SerializeField] private float m_offsetX = 4f;
    [SerializeField] private float m_offsetY = 1f;

    private void Update()
    {
        if (m_target == null) return;

        transform.position = new Vector3(
            m_target.position.x + m_offsetX,
            m_target.position.y + m_offsetY,
            transform.position.z
        );
    }
}
