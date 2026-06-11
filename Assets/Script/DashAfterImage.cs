using UnityEngine;

public class DashAfterImage : MonoBehaviour
{
    [SerializeField] private float m_lifeTime = 0.2f;

    private SpriteRenderer m_spriteRenderer;
    private Color m_startColor;
    private float m_timer;

    private void Awake()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(Sprite sprite, Vector3 position, Vector3 scale, bool flipX, int sortingOrder, Color color, float lifeTime)
    {
        if (m_spriteRenderer == null)
        {
            m_spriteRenderer = GetComponent<SpriteRenderer>();
        }

        transform.position = position;
        transform.localScale = scale;

        m_spriteRenderer.sprite = sprite;
        m_spriteRenderer.flipX = flipX;
        m_spriteRenderer.sortingOrder = sortingOrder - 1;
        m_spriteRenderer.color = color;

        m_startColor = color;
        m_lifeTime = lifeTime;
        m_timer = m_lifeTime;
    }

    private void Update()
    {
        m_timer -= Time.deltaTime;

        if (m_timer <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        float t = m_timer / m_lifeTime;
        Color color = m_startColor;
        color.a = m_startColor.a * t;
        m_spriteRenderer.color = color;
    }
}