using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    //==================================================
    //                 PARAMÈTRES - SCORE
    //==================================================

    [SerializeField] private TextMeshProUGUI m_texteScore;


    //==================================================
    //                 PARAMÈTRES - VITESSE
    //==================================================

    [SerializeField] private TextMeshProUGUI m_texteVitesse;


    //==================================================
    //                 UI - AFFICHAGE DU SCORE
    //==================================================

    public void AfficherScore(int score)
    {
        if (m_texteScore == null)
        {
            return;
        }

        m_texteScore.text = score.ToString();
    }


    //==================================================
    //                 UI - AFFICHAGE DE LA VITESSE
    //==================================================

    public void AfficherVitesse(float vitesse)
    {
        if (m_texteVitesse == null)
        {
            return;
        }

        m_texteVitesse.text = "Vitesse : " + vitesse.ToString("F1");
    }
}