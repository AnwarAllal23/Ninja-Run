using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LooseUI : MonoBehaviour
{
    //==================================================
    //                 PARAMÈTRES - TEXTES
    //==================================================

    [SerializeField] private TextMeshProUGUI m_texteScoreVie1;
    [SerializeField] private TextMeshProUGUI m_texteScoreVie2;
    [SerializeField] private TextMeshProUGUI m_texteScoreVie3;
    [SerializeField] private TextMeshProUGUI m_texteScoreGlobal;


    //==================================================
    //                 PARAMÈTRES - ANIMATION
    //==================================================

    [SerializeField] private float m_dureeAnimationScore = 0.8f;
    [SerializeField] private float m_pauseEntreScores = 0.25f;


    //==================================================
    //                 PARAMÈTRES - SCÈNE
    //==================================================

    [SerializeField] private string m_nomSceneMenuPrincipal = "MainMenu";


    //==================================================
    //                 UNITY - START
    //==================================================

    private void Start()
    {
        StartCoroutine(AfficherScores());
    }


    //==================================================
    //                 SCORE - AFFICHAGE PROGRESSIF
    //==================================================

    private IEnumerator AfficherScores()
    {
        int scoreVie1 = PlayerPrefs.GetInt("ScoreVie1", 0);
        int scoreVie2 = PlayerPrefs.GetInt("ScoreVie2", 0);
        int scoreVie3 = PlayerPrefs.GetInt("ScoreVie3", 0);
        int scoreGlobal = PlayerPrefs.GetInt("ScoreGlobal", 0);

        InitialiserTextes();

        yield return AnimerScore(m_texteScoreVie1, "Vie 1 : ", scoreVie1);
        yield return new WaitForSeconds(m_pauseEntreScores);

        yield return AnimerScore(m_texteScoreVie2, "Vie 2 : ", scoreVie2);
        yield return new WaitForSeconds(m_pauseEntreScores);

        yield return AnimerScore(m_texteScoreVie3, "Vie 3 : ", scoreVie3);
        yield return new WaitForSeconds(m_pauseEntreScores);

        yield return AnimerScore(m_texteScoreGlobal, "Score global : ", scoreGlobal);
    }


    //==================================================
    //                 SCORE - INITIALISATION
    //==================================================

    private void InitialiserTextes()
    {
        if (m_texteScoreVie1 != null)
        {
            m_texteScoreVie1.text = "Vie 1 : 0";
        }

        if (m_texteScoreVie2 != null)
        {
            m_texteScoreVie2.text = "Vie 2 : 0";
        }

        if (m_texteScoreVie3 != null)
        {
            m_texteScoreVie3.text = "Vie 3 : 0";
        }

        if (m_texteScoreGlobal != null)
        {
            m_texteScoreGlobal.text = "Score global : 0";
        }
    }


    //==================================================
    //                 SCORE - ANIMATION
    //==================================================

    private IEnumerator AnimerScore(TextMeshProUGUI texte, string prefixe, int scoreFinal)
    {
        if (texte == null)
        {
            yield break;
        }

        float temps = 0f;

        while (temps < m_dureeAnimationScore)
        {
            temps += Time.deltaTime;

            float progression = temps / m_dureeAnimationScore;
            int scoreActuel = Mathf.RoundToInt(Mathf.Lerp(0f, scoreFinal, progression));

            texte.text = prefixe + scoreActuel.ToString();

            yield return null;
        }

        texte.text = prefixe + scoreFinal.ToString();
    }


    //==================================================
    //                 BOUTON - RETOUR MENU
    //==================================================

    public void RetourMenuPrincipal()
    {
        SceneManager.LoadScene(m_nomSceneMenuPrincipal);
    }
}