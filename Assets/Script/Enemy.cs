using UnityEngine;

public class Enemy : MonoBehaviour
{
    //==================================================
    //                 VARIABLES - COMPONENTS
    //==================================================

    private Collider2D m_collider;


    //==================================================
    //                 UNITY - START
    //==================================================

    private void Start()
    {
        m_collider = GetComponent<Collider2D>();
    }


    //==================================================
    //                 UNITY - UPDATE
    //==================================================

    private void Update()
    {
        if (m_collider == null)
        {
            return;
        }

        if (PlayerMovement.IsDashActive)
        {
            m_collider.isTrigger = true;
        }
        else
        {
            m_collider.isTrigger = false;
        }
    }
}