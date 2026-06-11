using System.Collections.Generic;
using UnityEngine;

public class PlatformGenerator : MonoBehaviour
{
    //==================================================
    //                 PARAMÈTRES - JOUEUR / CAMÉRA
    //==================================================

    [SerializeField] private Transform m_joueur;
    [SerializeField] private Camera m_camera;


    //==================================================
    //                 PARAMÈTRES - PREFABS
    //==================================================

    [SerializeField] private GameObject m_prefabDebut;
    [SerializeField] private GameObject m_prefabMilieu;
    [SerializeField] private GameObject m_prefabFin;


    //==================================================
    //                 PARAMÈTRES - ENNEMI
    //==================================================

    [SerializeField] private GameObject m_prefabEnnemi;
    [SerializeField, Range(0f, 1f)] private float m_chanceApparitionEnnemi = 0.35f;
    [SerializeField] private float m_decalageYEnnemi = 1f;


    //==================================================
    //                 PARAMÈTRES - GEMME
    //==================================================

    [SerializeField] private GameObject m_prefabGemme;
    [SerializeField, Range(0f, 1f)] private float m_chanceApparitionGemme = 0.35f;
    [SerializeField] private float m_decalageYGemme = 1.5f;


    //==================================================
    //                 PARAMÈTRES - PLATEFORME
    //==================================================

    [SerializeField] private float m_largeurTuile = 1f;

    [SerializeField] private float m_hauteurPlateforme = 0f;

    [SerializeField] private float m_variationYMin = -2f;
    [SerializeField] private float m_variationYMax = 2f;
    [SerializeField] private float m_hauteurMinPlateforme = -8f;
    [SerializeField] private float m_hauteurMaxPlateforme = 8f;

    [SerializeField] private int m_nombreMilieuMin = 3;
    [SerializeField] private int m_nombreMilieuMax = 7;

    [SerializeField] private float m_distanceGenerationAvant = 20f;
    [SerializeField] private float m_ecartMin = 2f;
    [SerializeField] private float m_ecartMax = 4f;


    //==================================================
    //                 PARAMÈTRES - COLLIDER
    //==================================================

    [SerializeField] private float m_multiplicateurLargeurCollider = 1f;
    [SerializeField] private float m_hauteurCollider = 1f;
    [SerializeField] private float m_decalageYCollider = 0f;


    //==================================================
    //                 PARAMÈTRES - DESTRUCTION
    //==================================================

    [SerializeField] private float m_distanceDestructionDerriereJoueur = 15f;


    //==================================================
    //                 VARIABLES - GÉNÉRATION
    //==================================================

    private float m_prochainePositionX = 0f;
    private int m_indexPlateforme = 0;

    private Transform m_dernierPointFinPlateforme;
    private bool m_plateformeDejaGeneree = false;


    //==================================================
    //                 VARIABLES - LAYERS
    //==================================================

    private int m_layerSol = -1;
    private int m_layerEnnemi = -1;
    private int m_layerGemme = -1;


    //==================================================
    //                 VARIABLES - LISTE
    //==================================================

    private List<GameObject> m_plateformesGenerees = new List<GameObject>();


    //==================================================
    //                 UNITY - START
    //==================================================

    private void Start()
    {
        m_layerSol = LayerMask.NameToLayer("Ground");
        m_layerEnnemi = LayerMask.NameToLayer("Enemy");
        m_layerGemme = LayerMask.NameToLayer("Gem");

        for (int i = 0; i < 4; i++)
        {
            GeneratePlatform();
        }
    }


    //==================================================
    //                 UNITY - UPDATE
    //==================================================

    private void Update()
    {
        if (m_camera == null)
        {
            return;
        }

        float droiteCamera = m_camera.transform.position.x + (m_camera.orthographicSize * m_camera.aspect);

        int securite = 0;

        while (m_prochainePositionX < droiteCamera + m_distanceGenerationAvant && securite < 20)
        {
            GeneratePlatform();
            securite++;
        }

        DestroyOldPlatforms();
    }


    //==================================================
    //                 GÉNÉRATION - PLATEFORME
    //==================================================

    private void GeneratePlatform()
    {
        if (m_prefabDebut == null || m_prefabMilieu == null || m_prefabFin == null)
        {
            return;
        }

        int nombreMilieux = Random.Range(m_nombreMilieuMin, m_nombreMilieuMax + 1);
        int nombreTotalMorceaux = 2 + nombreMilieux;

        Vector3 positionDebutPlateforme = GetNextPlatformStartPosition();

        GameObject groupePlateforme = new GameObject("PlatformGroup_" + m_indexPlateforme);
        groupePlateforme.transform.position = positionDebutPlateforme;

        m_indexPlateforme++;

        if (m_layerSol != -1)
        {
            groupePlateforme.layer = m_layerSol;
        }

        List<Vector3> positionsObjetsMilieu = new List<Vector3>();


        //==================================================
        //                 MORCEAU DE DÉBUT
        //==================================================

        Transform dernierPointFin = InstantiatePieceWithStartEnd(
            m_prefabDebut,
            positionDebutPlateforme,
            groupePlateforme.transform
        );

        if (dernierPointFin == null)
        {
            Destroy(groupePlateforme);
            return;
        }


        //==================================================
        //                 MORCEAUX DU MILIEU
        //==================================================

        for (int i = 0; i < nombreMilieux; i++)
        {
            Vector3 positionDebutMilieu = dernierPointFin.position;

            Transform pointFinMilieu = InstantiatePieceWithStartEnd(
                m_prefabMilieu,
                positionDebutMilieu,
                groupePlateforme.transform
            );

            if (pointFinMilieu == null)
            {
                Destroy(groupePlateforme);
                return;
            }

            Vector3 positionMilieu = new Vector3(
                (positionDebutMilieu.x + pointFinMilieu.position.x) / 2f,
                positionDebutMilieu.y,
                0f
            );

            positionsObjetsMilieu.Add(positionMilieu);

            dernierPointFin = pointFinMilieu;
        }


        //==================================================
        //                 MORCEAU DE FIN
        //==================================================

        Transform pointFinFinal = InstantiatePieceWithStartEnd(
            m_prefabFin,
            dernierPointFin.position,
            groupePlateforme.transform
        );

        if (pointFinFinal == null)
        {
            Destroy(groupePlateforme);
            return;
        }


        //==================================================
        //                 ENNEMI + GEMME
        //==================================================

        TrySpawnEnemy(groupePlateforme.transform, positionsObjetsMilieu);
        TrySpawnGem(groupePlateforme.transform, positionsObjetsMilieu);


        //==================================================
        //                 COLLIDER DE LA PLATEFORME
        //==================================================

        CreatePlatformCollider(
            groupePlateforme,
            positionDebutPlateforme,
            pointFinFinal.position,
            nombreTotalMorceaux
        );


        //==================================================
        //                 SAUVEGARDE POUR LA SUITE
        //==================================================

        m_dernierPointFinPlateforme = pointFinFinal;
        m_prochainePositionX = pointFinFinal.position.x;
        m_plateformesGenerees.Add(groupePlateforme);

        m_plateformeDejaGeneree = true;


        //==================================================
        //                 PRÉPARATION DE LA HAUTEUR SUIVANTE
        //==================================================

        float variationY = Random.Range(m_variationYMin, m_variationYMax);
        m_hauteurPlateforme += variationY;
        m_hauteurPlateforme = Mathf.Clamp(m_hauteurPlateforme, m_hauteurMinPlateforme, m_hauteurMaxPlateforme);
    }


    //==================================================
    //                 GÉNÉRATION - POSITION DE DÉPART
    //==================================================

    private Vector3 GetNextPlatformStartPosition()
    {
        if (!m_plateformeDejaGeneree || m_dernierPointFinPlateforme == null)
        {
            return new Vector3(m_prochainePositionX, m_hauteurPlateforme, 0f);
        }

        float ecart = Random.Range(m_ecartMin, m_ecartMax) * m_largeurTuile;

        return new Vector3(
            m_dernierPointFinPlateforme.position.x + ecart,
            m_hauteurPlateforme,
            0f
        );
    }


    //==================================================
    //                 GÉNÉRATION - INSTANTIATE AVEC START / END
    //==================================================

    private Transform InstantiatePieceWithStartEnd(GameObject prefab, Vector3 positionDebutCible, Transform parent)
    {
        GameObject morceau = Instantiate(
            prefab,
            Vector3.zero,
            Quaternion.identity,
            parent
        );

        Transform pointDebut = morceau.transform.Find("start");
        Transform pointFin = morceau.transform.Find("end");

        if (pointDebut == null)
        {
            Destroy(morceau);
            return null;
        }

        if (pointFin == null)
        {
            Destroy(morceau);
            return null;
        }

        Vector3 decalage = positionDebutCible - pointDebut.position;
        morceau.transform.position += decalage;

        SetLayerRecursively(morceau, m_layerSol);

        return pointFin;
    }


    //==================================================
    //                 ENNEMI - APPARITION
    //==================================================

    private void TrySpawnEnemy(Transform parent, List<Vector3> positionsObjetsMilieu)
    {
        if (m_prefabEnnemi == null)
        {
            return;
        }

        if (positionsObjetsMilieu == null || positionsObjetsMilieu.Count == 0)
        {
            return;
        }

        float tirage = Random.value;

        if (tirage > m_chanceApparitionEnnemi)
        {
            return;
        }

        int indexMilieuAleatoire = Random.Range(0, positionsObjetsMilieu.Count);

        Vector3 positionEnnemi = new Vector3(
            positionsObjetsMilieu[indexMilieuAleatoire].x,
            positionsObjetsMilieu[indexMilieuAleatoire].y + m_decalageYEnnemi,
            0f
        );

        GameObject ennemi = Instantiate(
            m_prefabEnnemi,
            positionEnnemi,
            Quaternion.identity,
            parent
        );

        SetLayerRecursively(ennemi, m_layerEnnemi);
    }


    //==================================================
    //                 GEMME - APPARITION
    //==================================================

    private void TrySpawnGem(Transform parent, List<Vector3> positionsObjetsMilieu)
    {
        if (m_prefabGemme == null)
        {
            return;
        }

        if (positionsObjetsMilieu == null || positionsObjetsMilieu.Count == 0)
        {
            return;
        }

        float tirage = Random.value;

        if (tirage > m_chanceApparitionGemme)
        {
            return;
        }

        int indexMilieuAleatoire = Random.Range(0, positionsObjetsMilieu.Count);

        Vector3 positionGemme = new Vector3(
            positionsObjetsMilieu[indexMilieuAleatoire].x,
            positionsObjetsMilieu[indexMilieuAleatoire].y + m_decalageYGemme,
            0f
        );

        GameObject gemme = Instantiate(
            m_prefabGemme,
            positionGemme,
            Quaternion.identity,
            parent
        );

        SetLayerRecursively(gemme, m_layerGemme);
    }


    //==================================================
    //                 COLLIDER - GROUPE DE PLATEFORME
    //==================================================

    private void CreatePlatformCollider(GameObject groupePlateforme, Vector3 positionDebut, Vector3 positionFin, int nombreTotalMorceaux)
    {
        BoxCollider2D boite = groupePlateforme.AddComponent<BoxCollider2D>();

        float largeurVisuelle = Mathf.Abs(positionFin.x - positionDebut.x);

        if (largeurVisuelle <= 0.01f)
        {
            largeurVisuelle = nombreTotalMorceaux * m_largeurTuile;
        }

        float largeurCollider = largeurVisuelle * m_multiplicateurLargeurCollider;

        boite.size = new Vector2(largeurCollider, m_hauteurCollider);

        float centreX = (positionDebut.x + positionFin.x) / 2f;
        float decalageX = centreX - groupePlateforme.transform.position.x;

        boite.offset = new Vector2(decalageX, m_decalageYCollider);
    }


    //==================================================
    //                 DESTRUCTION - ANCIENNES PLATEFORMES
    //==================================================

    private void DestroyOldPlatforms()
    {
        if (m_joueur == null)
        {
            return;
        }

        for (int i = m_plateformesGenerees.Count - 1; i >= 0; i--)
        {
            GameObject plateforme = m_plateformesGenerees[i];

            if (plateforme == null)
            {
                m_plateformesGenerees.RemoveAt(i);
                continue;
            }

            BoxCollider2D boite = plateforme.GetComponent<BoxCollider2D>();

            if (boite == null)
            {
                continue;
            }

            float bordDroitPlateforme = plateforme.transform.position.x + boite.offset.x + (boite.size.x * 0.5f);

            if (bordDroitPlateforme < m_joueur.position.x - m_distanceDestructionDerriereJoueur)
            {
                Destroy(plateforme);
                m_plateformesGenerees.RemoveAt(i);
            }
        }
    }


    //==================================================
    //                 LAYER - APPLIQUER AUX ENFANTS
    //==================================================

    private void SetLayerRecursively(GameObject objet, int layer)
    {
        if (layer == -1 || objet == null)
        {
            return;
        }

        objet.layer = layer;

        foreach (Transform enfant in objet.transform)
        {
            SetLayerRecursively(enfant.gameObject, layer);
        }
    }
}