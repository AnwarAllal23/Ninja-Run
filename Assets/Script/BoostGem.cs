using UnityEngine;

public class BoostGem : MonoBehaviour
{
    [SerializeField] private float m_boostForce = 30f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerMovement player = collision.GetComponent<PlayerMovement>();

        if (player != null)
        {
            player.Boost(m_boostForce);
            Destroy(gameObject);
        }
    }
}