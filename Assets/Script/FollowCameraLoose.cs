using UnityEngine;

public class FollowCameraLoose : MonoBehaviour
{
    [SerializeField] private Transform m_cameraTransform;
    [SerializeField] private float m_offsetX = 0f;
    [SerializeField] private float m_fixedY = -5f;

    private void Start()
    {
        if (m_cameraTransform == null && Camera.main != null)
        {
            m_cameraTransform = Camera.main.transform;
        }
    }

    private void LateUpdate()
    {
        if (m_cameraTransform == null) return;

        transform.position = new Vector3(
            m_cameraTransform.position.x + m_offsetX,
            m_fixedY,
            transform.position.z
        );
    }
}
