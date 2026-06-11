using UnityEngine;

public class PetalsFollow : MonoBehaviour
{
    //==================================================
    //                 PARAMÈTRES - CAMÉRA
    //==================================================

    [SerializeField] private Transform m_camera;


    //==================================================
    //                 PARAMÈTRES - POSITION
    //==================================================

    [SerializeField] private float m_decalageX = 0f;


    //==================================================
    //                 VARIABLES - POSITION DE DÉPART
    //==================================================

    private float m_positionYDepart;
    private float m_positionZDepart;


    //==================================================
    //                 UNITY - START
    //==================================================

    private void Start()
    {
        if (m_camera == null && Camera.main != null)
        {
            m_camera = Camera.main.transform;
        }

        m_positionYDepart = transform.position.y;
        m_positionZDepart = transform.position.z;
    }


    //==================================================
    //                 UNITY - LATE UPDATE
    //==================================================

    private void LateUpdate()
    {
        if (m_camera == null)
        {
            return;
        }

        transform.position = new Vector3(
            m_camera.position.x + m_decalageX,
            m_positionYDepart,
            m_positionZDepart
        );
    }
}
