using UnityEngine;

public class AnimationGem : MonoBehaviour
{
    [SerializeField] private float m_Amplitude = 0.2f;
    [SerializeField] private float m_Speed = 2f;

    private Vector3 m_startPosition;

    void Start()
    {
        m_startPosition = transform.localPosition;
    }

    void Update()
    {
        Vector3 position = m_startPosition;
        position.y += Mathf.Sin(Time.time * m_Speed) * m_Amplitude;
        transform.localPosition = position;
    }
}

