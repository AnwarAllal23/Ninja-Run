using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private string m_gameSceneName;
    [SerializeField] private InputActionAsset m_action;

    private InputAction m_sceneChangerAction;

    void Start()
    {
        m_sceneChangerAction = m_action.FindAction("SceneChanger");
    }

    void Update()
    {
        if (m_sceneChangerAction.WasPressedThisFrame())
        {
            SceneManager.LoadScene(m_gameSceneName);
        }
    }
}
