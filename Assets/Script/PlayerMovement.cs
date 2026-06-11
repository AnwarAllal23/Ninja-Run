using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    //==================================================
    //                 VARIABLE PUBLIQUE DU DASH
    //==================================================

    public static bool IsDashActive;


    //==================================================
    //                 PARAMÈTRES - DÉBUT DU JEU
    //==================================================

    [SerializeField] private GameObject m_messageDebut;


    //==================================================
    //                 PARAMÈTRES - VIES
    //==================================================

    [SerializeField] private int m_nombreViesMax = 3;


    //==================================================
    //                 PARAMÈTRES - HUD / SCORE
    //==================================================

    [SerializeField] private GameHUD m_gameHUD;
    [SerializeField] private int m_scoreGem = 30;


    //==================================================
    //                 PARAMÈTRES - RUN
    //==================================================

    [SerializeField] private float m_startSpeed = 8f;
    [SerializeField] private float m_maxSpeed = 20f;
    [SerializeField] private float m_speedIncreasePerSecond = 0.25f;


    //==================================================
    //                 PARAMÈTRES - JUMP
    //==================================================

    [SerializeField] private float m_jumpForce = 12f;
    [SerializeField] private int m_maxJumpCount = 2;


    //==================================================
    //                 PARAMÈTRES - DASH
    //==================================================

    [SerializeField] private float m_dashSpeed = 22f;
    [SerializeField] private float m_dashDuration = 0.18f;
    [SerializeField] private float m_dashCooldown = 0.6f;
    [SerializeField] private float m_dashVerticalVelocity = 0f;


    //==================================================
    //                 PARAMÈTRES - DASH EFFECT
    //==================================================

    [SerializeField] private GameObject m_dashAfterImagePrefab;
    [SerializeField] private float m_afterImageSpawnInterval = 0.035f;
    [SerializeField] private float m_afterImageLifeTime = 0.18f;
    [SerializeField] private Color m_afterImageColor = new Color(0.03f, 0.04f, 0.08f, 0.55f);

    [SerializeField] private ParticleSystem m_afterImageSmokePrefab;
    [SerializeField] private Vector3 m_afterImageSmokeOffset = new Vector3(-0.15f, 0f, 0f);


    //==================================================
    //                 PARAMÈTRES - SCÈNE
    //==================================================

    [SerializeField] private string SceneLooseName;


    //==================================================
    //                 PARAMÈTRES - INPUT
    //==================================================

    [SerializeField] private InputActionAsset m_action;


    //==================================================
    //                 PARAMÈTRES - ANIMATION
    //==================================================

    [SerializeField] private Animator m_animator;


    //==================================================
    //                 PARAMÈTRES - AUDIO
    //==================================================

    [SerializeField] private AudioClip m_sonBoost;
    [SerializeField] private AudioClip m_sonDash;
    [SerializeField] private AudioSource m_musiqueJeu;


    //==================================================
    //                 PARAMÈTRES - MORT SI BLOQUÉ
    //==================================================

    [SerializeField] private float m_minDistanceBeforeLoose = 0.01f;
    [SerializeField] private float m_blockedTimeBeforeLoose = 0.15f;


    //==================================================
    //                 VARIABLES - DÉBUT DU JEU
    //==================================================

    private bool m_jeuCommence;
    private bool m_joueurMort;


    //==================================================
    //                 VARIABLES - INPUT
    //==================================================

    private InputAction m_beginAction;
    private InputAction m_jumpAction;
    private InputAction m_dashAction;


    //==================================================
    //                 VARIABLES - COMPOSANTS
    //==================================================

    private Rigidbody2D m_body;
    private SpriteRenderer m_spriteRenderer;
    private AudioSource m_sourceAudio;


    //==================================================
    //                 VARIABLES - RUN
    //==================================================

    private float m_currentSpeed;


    //==================================================
    //                 VARIABLES - JUMP
    //==================================================

    private bool m_onGround;
    private int m_currentJumpCount;


    //==================================================
    //                 VARIABLES - DASH
    //==================================================

    private bool m_isDashing;
    private float m_dashTimer;
    private float m_dashCooldownTimer;
    private float m_afterImageTimer;


    //==================================================
    //                 VARIABLES - DEATH
    //==================================================

    private float m_blockedTimer;
    private float m_lastPositionX;


    //==================================================
    //                 VARIABLES - SCORE
    //==================================================

    private float m_positionXDepart;
    private int m_score;
    private int m_bonusScore;


    //==================================================
    //                 VARIABLES - LAYERS
    //==================================================

    private int m_playerLayer;
    private int m_groundLayer;
    private int m_looseLayer;
    private int m_enemyLayer;


    //==================================================
    //                 UNITY - START
    //==================================================

    private void Start()
    {
        InitialiserPartieSiNecessaire();

        IsDashActive = false;

        m_jeuCommence = false;
        m_joueurMort = false;

        if (m_messageDebut != null)
        {
            m_messageDebut.SetActive(true);
        }

        if (m_musiqueJeu != null)
        {
            m_musiqueJeu.Stop();
        }

        if (m_action != null)
        {
            m_action.Enable();

            m_beginAction = m_action.FindAction("Begin");
            m_jumpAction = m_action.FindAction("Jump");
            m_dashAction = m_action.FindAction("Dash");
        }

        m_body = GetComponent<Rigidbody2D>();
        m_spriteRenderer = GetComponent<SpriteRenderer>();
        m_sourceAudio = GetComponent<AudioSource>();

        if (m_animator == null)
        {
            m_animator = GetComponent<Animator>();
        }

        m_playerLayer = LayerMask.NameToLayer("Player");
        m_groundLayer = LayerMask.NameToLayer("Ground");
        m_looseLayer = LayerMask.NameToLayer("Loose");
        m_enemyLayer = LayerMask.NameToLayer("Enemy");

        m_currentSpeed = m_startSpeed;

        m_onGround = false;
        m_currentJumpCount = 0;

        m_isDashing = false;
        m_dashTimer = 0f;
        m_dashCooldownTimer = 0f;
        m_afterImageTimer = 0f;

        m_blockedTimer = 0f;
        m_lastPositionX = transform.position.x;

        m_positionXDepart = transform.position.x;
        m_score = 0;
        m_bonusScore = 0;

        Score(false);
    }


    //==================================================
    //                 UNITY - UPDATE
    //==================================================

    private void Update()
    {
        if (m_joueurMort)
        {
            return;
        }

        StartGame();

        AutoRun();
        Vitesse();

        if (!m_jeuCommence)
        {
            PlayerAnimation();
            return;
        }

        Jump();
        Dash();

        UpdatePlayerLayer();
        PlayerAnimation();

        Score(false);
        DeathCondition();
    }


    //==================================================
    //                 PARTIE - INITIALISATION DES 3 VIES
    //==================================================

    private void InitialiserPartieSiNecessaire()
    {
        int partieEnCours = PlayerPrefs.GetInt("PartieEnCours", 0);

        if (partieEnCours == 0)
        {
            PlayerPrefs.SetInt("PartieEnCours", 1);

            PlayerPrefs.SetInt("NombreMortsPartie", 0);

            PlayerPrefs.SetInt("ScoreVie1", 0);
            PlayerPrefs.SetInt("ScoreVie2", 0);
            PlayerPrefs.SetInt("ScoreVie3", 0);

            PlayerPrefs.SetInt("ScoreGlobal", 0);

            PlayerPrefs.Save();
        }
    }


    //==================================================
    //                 START GAME - INPUT BEGIN
    //==================================================

    private void StartGame()
    {
        if (m_jeuCommence)
        {
            return;
        }

        if (m_beginAction == null)
        {
            return;
        }

        if (m_beginAction.WasPressedThisFrame())
        {
            m_jeuCommence = true;

            m_lastPositionX = transform.position.x;
            m_positionXDepart = transform.position.x;

            if (m_messageDebut != null)
            {
                Destroy(m_messageDebut);
            }

            if (m_musiqueJeu != null)
            {
                m_musiqueJeu.Play();
            }
        }
    }


    //==================================================
    //                 RUN - MOUVEMENT AUTOMATIQUE
    //==================================================

    private void AutoRun()
    {
        if (m_body == null)
        {
            return;
        }

        Vector2 velocity = m_body.linearVelocity;

        if (!m_jeuCommence)
        {
            velocity.x = 0f;
            m_body.linearVelocity = velocity;
            return;
        }

        if (m_isDashing)
        {
            velocity.x = m_dashSpeed;
            velocity.y = m_dashVerticalVelocity;
        }
        else
        {
            m_currentSpeed += m_speedIncreasePerSecond * Time.deltaTime;
            m_currentSpeed = Mathf.Clamp(m_currentSpeed, m_startSpeed, m_maxSpeed);

            velocity.x = m_currentSpeed;
        }

        m_body.linearVelocity = velocity;
    }


    //==================================================
    //                 JUMP - INPUT + SAUT
    //==================================================

    private void Jump()
    {
        if (m_body == null)
        {
            return;
        }

        if (!m_jeuCommence)
        {
            return;
        }

        if (m_isDashing)
        {
            return;
        }

        if (m_jumpAction == null)
        {
            return;
        }

        if (m_jumpAction.WasPressedThisFrame() && m_currentJumpCount < m_maxJumpCount)
        {
            Vector2 velocity = m_body.linearVelocity;
            velocity.y = 0f;
            m_body.linearVelocity = velocity;

            m_body.AddForce(Vector2.up * m_jumpForce, ForceMode2D.Impulse);

            m_currentJumpCount++;
            m_onGround = false;
        }
    }


    //==================================================
    //                 DASH - INPUT + ÉTAT DU DASH
    //==================================================

    private void Dash()
    {
        if (m_body == null)
        {
            return;
        }

        if (!m_jeuCommence)
        {
            return;
        }

        if (m_dashCooldownTimer > 0f)
        {
            m_dashCooldownTimer -= Time.deltaTime;
        }

        if (!m_isDashing && m_dashAction != null && m_dashCooldownTimer <= 0f)
        {
            if (m_dashAction.WasPressedThisFrame())
            {
                m_isDashing = true;
                IsDashActive = true;

                m_dashTimer = m_dashDuration;
                m_dashCooldownTimer = m_dashCooldown;
                m_afterImageTimer = 0f;

                Vector2 velocity = m_body.linearVelocity;
                velocity.x = m_dashSpeed;
                velocity.y = m_dashVerticalVelocity;
                m_body.linearVelocity = velocity;

                if (m_sourceAudio != null && m_sonDash != null)
                {
                    m_sourceAudio.PlayOneShot(m_sonDash);
                }

                DashEffect();
            }
        }

        if (!m_isDashing)
        {
            IsDashActive = false;
            return;
        }

        m_dashTimer -= Time.deltaTime;
        m_afterImageTimer -= Time.deltaTime;

        if (m_afterImageTimer <= 0f)
        {
            DashEffect();
            m_afterImageTimer = m_afterImageSpawnInterval;
        }

        if (m_dashTimer <= 0f)
        {
            m_isDashing = false;
            IsDashActive = false;
        }
    }


    //==================================================
    //                 DASH - AFTER IMAGE + FUMÉE
    //==================================================

    private void DashEffect()
    {
        if (m_dashAfterImagePrefab == null)
        {
            return;
        }

        if (m_spriteRenderer == null)
        {
            return;
        }

        if (m_spriteRenderer.sprite == null)
        {
            return;
        }

        Vector3 spawnPosition = transform.position;
        Vector3 scale = transform.localScale * 1.02f;

        GameObject obj = Instantiate(m_dashAfterImagePrefab);
        DashAfterImage afterImage = obj.GetComponent<DashAfterImage>();

        if (afterImage != null)
        {
            afterImage.Init(
                m_spriteRenderer.sprite,
                spawnPosition,
                scale,
                m_spriteRenderer.flipX,
                m_spriteRenderer.sortingOrder,
                m_afterImageColor,
                m_afterImageLifeTime
            );
        }

        if (m_afterImageSmokePrefab != null)
        {
            Vector3 smokePosition = spawnPosition + m_afterImageSmokeOffset;

            ParticleSystem smoke = Instantiate(m_afterImageSmokePrefab, smokePosition, Quaternion.identity);
            smoke.Play();

            float lifeTime = smoke.main.duration;

            if (smoke.main.startLifetime.mode == ParticleSystemCurveMode.TwoConstants)
            {
                lifeTime += smoke.main.startLifetime.constantMax;
            }
            else
            {
                lifeTime += smoke.main.startLifetime.constant;
            }

            Destroy(smoke.gameObject, lifeTime + 0.25f);
        }
    }


    //==================================================
    //                 BOOST - GEMME
    //==================================================

    public void Boost(float force)
    {
        m_bonusScore += m_scoreGem;

        Score(false);

        if (m_sourceAudio != null && m_sonBoost != null)
        {
            m_sourceAudio.PlayOneShot(m_sonBoost);
        }
    }


    //==================================================
    //                 SCORE - CALCUL + HUD
    //==================================================

    private void Score(bool sauvegarderScoreFinal)
    {
        float distanceParcourue = transform.position.x - m_positionXDepart;

        if (distanceParcourue < 0f)
        {
            distanceParcourue = 0f;
        }

        int scoreDistance = Mathf.FloorToInt(distanceParcourue);

        m_score = scoreDistance + m_bonusScore;

        if (m_gameHUD != null)
        {
            m_gameHUD.AfficherScore(m_score);
        }

        if (sauvegarderScoreFinal)
        {
            SauvegarderScoreDeLaVie();
        }
    }


    //==================================================
    //                 SCORE - SAUVEGARDE D'UNE VIE
    //==================================================

    private void SauvegarderScoreDeLaVie()
    {
        int nombreMortsPartie = PlayerPrefs.GetInt("NombreMortsPartie", 0);

        if (nombreMortsPartie == 0)
        {
            PlayerPrefs.SetInt("ScoreVie1", m_score);
        }
        else if (nombreMortsPartie == 1)
        {
            PlayerPrefs.SetInt("ScoreVie2", m_score);
        }
        else if (nombreMortsPartie == 2)
        {
            PlayerPrefs.SetInt("ScoreVie3", m_score);
        }

        nombreMortsPartie++;

        PlayerPrefs.SetInt("NombreMortsPartie", nombreMortsPartie);

        int scoreVie1 = PlayerPrefs.GetInt("ScoreVie1", 0);
        int scoreVie2 = PlayerPrefs.GetInt("ScoreVie2", 0);
        int scoreVie3 = PlayerPrefs.GetInt("ScoreVie3", 0);

        int scoreGlobal = scoreVie1 + scoreVie2 + scoreVie3;

        PlayerPrefs.SetInt("ScoreGlobal", scoreGlobal);

        PlayerPrefs.Save();
    }


    //==================================================
    //                 GAME OVER / VIES
    //==================================================

    private void GameOver()
    {
        if (m_joueurMort)
        {
            return;
        }

        m_joueurMort = true;

        Score(true);

        int nombreMortsPartie = PlayerPrefs.GetInt("NombreMortsPartie", 0);

        if (nombreMortsPartie < m_nombreViesMax)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            PlayerPrefs.SetInt("PartieEnCours", 0);
            PlayerPrefs.Save();

            SceneManager.LoadScene(SceneLooseName);
        }
    }


    //==================================================
    //                 DEATH - CONDITIONS DE MORT
    //==================================================

    private void DeathCondition()
    {
        if (!m_jeuCommence)
        {
            return;
        }

        if (m_isDashing)
        {
            m_blockedTimer = 0f;
            m_lastPositionX = transform.position.x;
            return;
        }

        float distanceMoved = transform.position.x - m_lastPositionX;

        if (distanceMoved < m_minDistanceBeforeLoose)
        {
            m_blockedTimer += Time.deltaTime;

            if (m_blockedTimer >= m_blockedTimeBeforeLoose)
            {
                GameOver();
            }
        }
        else
        {
            m_blockedTimer = 0f;
        }

        m_lastPositionX = transform.position.x;
    }


    //==================================================
    //                 LAYER - JOUEUR
    //==================================================

    private void UpdatePlayerLayer()
    {
        if (m_playerLayer == -1)
        {
            return;
        }

        gameObject.layer = m_playerLayer;
    }


    //==================================================
    //                 ANIMATION + DIRECTION DU SPRITE
    //==================================================

    private void PlayerAnimation()
    {
        if (m_spriteRenderer != null)
        {
            m_spriteRenderer.flipX = false;
        }

        if (m_animator == null)
        {
            return;
        }

        if (!m_jeuCommence)
        {
            m_animator.SetBool("IsRunning", false);
            m_animator.SetBool("IsJumping", false);
            m_animator.SetBool("IsDashing", false);
            return;
        }

        bool isRunning = m_onGround && !m_isDashing;
        bool isJumping = !m_onGround && !m_isDashing;

        m_animator.SetBool("IsRunning", isRunning);
        m_animator.SetBool("IsJumping", isJumping);
        m_animator.SetBool("IsDashing", m_isDashing);
    }


    //==================================================
    //                 COLLISION - SOL / ENEMY
    //==================================================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == m_groundLayer)
        {
            m_onGround = true;
            m_currentJumpCount = 0;
            return;
        }

        if (collision.gameObject.layer == m_enemyLayer)
        {
            if (!m_jeuCommence)
            {
                return;
            }

            if (!m_isDashing)
            {
                GameOver();
            }

            return;
        }
    }


    //==================================================
    //                 TRIGGER - LOOSE / ENEMY
    //==================================================

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!m_jeuCommence)
        {
            return;
        }

        if (collision.gameObject.layer == m_looseLayer)
        {
            GameOver();
            return;
        }

        if (collision.gameObject.layer == m_enemyLayer)
        {
            if (m_isDashing)
            {
                return;
            }

            GameOver();
            return;
        }
    }


    //==================================================
    //                 VITESSE - AFFICHAGE HUD
    //==================================================

    private void Vitesse()
    {
        if (m_body == null)
        {
            return;
        }

        float vitesseActuelle = Mathf.Abs(m_body.linearVelocity.x);

        if (!m_jeuCommence)
        {
            vitesseActuelle = 0f;
        }

        if (m_gameHUD != null)
        {
            m_gameHUD.AfficherVitesse(vitesseActuelle);
        }
    }
}