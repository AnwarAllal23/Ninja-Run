using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] string m_gameScene;
    public void OnStartClicked()
    {
        SceneManager.LoadScene(m_gameScene);
    }
}
