using System.Collections;
using UnityEngine;
using DG.Tweening;

public class PlayerController : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] Rigidbody rb;
    [SerializeField] public Animator myAnim;

    [Header("Movement Settings")]
    [Tooltip("This variable represents player speed")]
    [SerializeField] public float speed = 5f;
    [Tooltip("This variable represents left-right movement distance")]
    [SerializeField] public float shift = 2f;
    [SerializeField] private float maxSpeed = 15f;
    [SerializeField] private float speedIncreaseAmount = 0.3f;
    [SerializeField] private float speedIncreaseInterval = 10f;

    [Header("Game State")]
    public int score;
    public bool isDead;
    [HideInInspector] public bool isStart;
    [SerializeField] public float floatScore;
    [SerializeField] public float passedTime;

    [Header("Power-ups")]
    public bool is2XActive;
    public bool isShieldActive;
    public bool isMagnetActive;
    [SerializeField] public int Health = 3;
    [SerializeField] private int maxHealth = 5;

    [Header("Movement Control")]
    [SerializeField] public bool isLeft, isMiddle, isRight;
    public float beforeSpeed;
    public bool isMove;

    [Header("Audio")]
    [SerializeField] AudioClip BonusSound, CoinSound, DeathSound, MagnetCoinSound, ShieldSound;
    [SerializeField] AudioSource PlayerSound;

    [Header("VFX")]
    [SerializeField] GameObject CoinCollectedVFX, deathVFX, HealthDeclineVFX, MagnetVFX, WallBreakVFX, ShieldVFX;
    [SerializeField] GameObject explosionVFX; //
    public float moveSpeed = 30f;       // Maksimum hareket hızı
    public float acceleration = 20f;    // Hızlanma oranı
    public float deceleration = 25f;   // Yavaşlama oranı
    public float tiltAmount = 20f;     // Kanat eğilme açısı
    public float xLimit = 2f;          // Sağ-sol sınır

    private float currentSpeed = 0f;   // Anlık hız
    private float targetSpeed = 0f;    // Gitmek istediğimiz hız


    void Start()
    {
        isMiddle = true;
        Health = 3;
        UpdateLaneState();

        Debug.Log("=== PLAYER CONTROLLER START ===");
        Debug.Log("Player Health: " + Health);
        Debug.Log("Player Position: " + transform.position);

        // Collider kontrolü
        Collider playerCol = GetComponent<Collider>();
        if (playerCol == null)
        {
            Debug.LogError("PLAYER'DA COLLIDER YOK!");
        }
        else
        {
            Debug.Log("Player Collider: " + playerCol.GetType().Name + ", IsTrigger: " + playerCol.isTrigger);
        }

        // Rigidbody kontrolü
        Rigidbody playerRb = GetComponent<Rigidbody>();
        if (playerRb == null)
        {
            Debug.LogError("PLAYER'DA RIGIDBODY YOK!");
        }
        else
        {
            Debug.Log("Player Rigidbody: Kinematic=" + playerRb.isKinematic);
        }
    }

    void Update()
    {
        // A ve D tuşlarıyla giriş al
        float horizontalInput = Input.GetAxisRaw("Horizontal");

        // Hedef hızı ayarla (A: -moveSpeed, D: moveSpeed, hiçbir tuş: 0)
        targetSpeed = horizontalInput * moveSpeed;

        // Hızlanma ve yavaşlama (smooth hareket)
        if (Mathf.Abs(targetSpeed) > 0.1f)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, deceleration * Time.deltaTime);
        }

        // Pozisyonu güncelle
        Vector3 newPosition = transform.position + Vector3.right * currentSpeed * Time.deltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, -xLimit, xLimit);
        transform.position = newPosition;

        // Kanat eğilmesi (tilt)
        float tilt = -currentSpeed / moveSpeed * tiltAmount;
        transform.rotation = Quaternion.Euler(0f, 0f, tilt);
    }


    void moveCharacter()
    {
        // Score calculation
        floatScore += Time.deltaTime;
        if (floatScore > 1)
        {
            score += 1;
            floatScore = 0;
        }

        // Speed increase with limit
        if (passedTime > speedIncreaseInterval && speed < maxSpeed)
        {
            speed += speedIncreaseAmount;
            passedTime = 0;
        }

        // Forward movement
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // Left-Right movement
        if (Input.GetKeyDown(KeyCode.A) && !isLeft && !isMove)
        {
            MoveLeft();
        }
        else if (Input.GetKeyDown(KeyCode.D) && !isRight && !isMove)
        {
            MoveRight();
        }
    }

    void MoveLeft()
    {
        float targetX = transform.position.x - shift;
        if (targetX >= -2f)
        {
            transform.DOMoveX(targetX, 0.3f).SetEase(Ease.OutQuad).OnComplete(() => {
                isMove = false;
                UpdateLaneState();
            });
            isMove = true;
        }
    }

    void MoveRight()
    {
        float targetX = transform.position.x + shift;
        if (targetX <= 2f)
        {
            transform.DOMoveX(targetX, 0.3f).SetEase(Ease.OutQuad).OnComplete(() => {
                isMove = false;
                UpdateLaneState();
            });
            isMove = true;
        }
    }

    void UpdateLaneState()
    {
        float x = transform.position.x;
        isLeft = (x <= -1.5f);
        isMiddle = (x > -1.5f && x < 1.5f);
        isRight = (x >= 1.5f);
    }

    // METEOR ÇARPMA SİSTEMİ - DÜZELTİLDİ
    private void OnCollisionEnter(Collision other)
    {
        Debug.Log("=== PLAYER COLLISION ===");
        Debug.Log("Player çarpıştı: " + other.gameObject.name + " (Tag: " + other.gameObject.tag + ")");

        if (other.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("METEOR İLE ÇARPIŞMA TESPİT EDİLDİ!");

            Obstacle obstacle = other.gameObject.GetComponent<Obstacle>();
            int damage = obstacle != null ? obstacle.damage : 1;

            Debug.Log("Alınacak damage: " + damage);
            Debug.Log("Mevcut Health: " + Health);
            Debug.Log("Shield aktif mi: " + isShieldActive);

            if (isShieldActive)
            {
                Debug.Log("Shield aktif - meteor yok ediliyor, shield kaybediliyor");

                // Shield'i kapat
                isShieldActive = false;

                // Meteor'u yok et
                Destroy(other.gameObject);

                // Efektler
                CreateVFX(WallBreakVFX, other.transform.position);
                if (PlayerSound != null && ShieldSound != null)
                {
                    PlayerSound.PlayOneShot(ShieldSound);
                }

                Debug.Log("Shield ile meteor yok edildi!");
            }
            else
            {
                Debug.Log("Shield YOK - hasar alınacak!");

                // Hasar al
                TakeDamage(damage, other.gameObject);
            }
        }
    }

    // YENİ METHOD: Hasar alma sistemi
    public void TakeDamage(int damage, GameObject obstacle)
    {
        Debug.Log($"=== HASAR ALMA ===");
        Debug.Log($"Önceki can: {Health}");
        Debug.Log($"Alınan hasar: {damage}");

        Health -= damage;

        Debug.Log($"Sonraki can: {Health}");

        // Hasar efekti
        CreateVFX(HealthDeclineVFX, transform.position, transform);

        if (Health <= 0)
        {
            Debug.Log("CAN SIFIR - ÖLÜM!");
            Die();
        }
        else
        {
            Debug.Log("Hala yaşıyor - meteor yok ediliyor");

            // Meteor'u yok et
            if (obstacle != null)
            {
                Destroy(obstacle);
                CreateVFX(WallBreakVFX, obstacle.transform.position);
            }
        }
    }

    private void Die()
    {
        Debug.Log("=== PLAYER ÖLÜYOR ===");

        if (myAnim != null)
        {
            myAnim.SetBool("Death", true);
            myAnim.SetBool("Run", false);
        }

        if (PlayerSound != null && DeathSound != null)
        {
            PlayerSound.PlayOneShot(DeathSound);
        }

        isDead = true;

        // Normal ölüm efekti
        CreateVFX(deathVFX, transform.position);

        // 💥 Patlama efekti
        if (explosionVFX != null)
        {
            GameObject explosion = Instantiate(explosionVFX, transform.position, Quaternion.identity);
            Destroy(explosion, 3f); // 3 saniye sonra yok olsun
        }

        Debug.Log("Player öldü! isDead = " + isDead);

        // Player'ı yok et
        Destroy(gameObject, 0.1f); // 0.1 saniye gecikme ile yok olur
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectable"))
        {
            Debug.Log("Collectable toplandı: " + other.name);

            Collectables collectables = other.GetComponent<Collectables>();

            switch (collectables.CollectablesEnum)
            {
                case CollectablesEnum.Coin:
                    AddScore(collectables.ToBeAddedScore);
                    break;
                case CollectablesEnum.Shield:
                    ActiveShield();
                    break;
                case CollectablesEnum.Score2X:
                    ActivateBonus();
                    break;
                case CollectablesEnum.Health:
                    AddHealth(collectables.ToBeAddedHealth);
                    break;
                case CollectablesEnum.SpeedUp:
                    AddSpeed(collectables.ToBeAddedSpeed);
                    break;
                case CollectablesEnum.Magnet:
                    ActiveMagnet();
                    break;
            }
            Destroy(other.gameObject);
        }
    }

    // Power-up Methods
    void ActiveMagnet()
    {
        isMagnetActive = true;
        CreateVFX(MagnetVFX, transform.position, transform, 5f);
        StartCoroutine(DeactivateMagnetCoroutine());
    }

    IEnumerator DeactivateMagnetCoroutine()
    {
        yield return new WaitForSeconds(5f);
        isMagnetActive = false;
    }

    void AddSpeed(int toBeAddedSpeed)
    {
        beforeSpeed = speed;
        speed += toBeAddedSpeed;
        StartCoroutine(BackToOriginalSpeedCoroutine());
    }

    IEnumerator BackToOriginalSpeedCoroutine()
    {
        yield return new WaitForSeconds(5f);
        speed = beforeSpeed;
    }

    void ActivateBonus()
    {
        is2XActive = true;
        if (BonusSound != null)
        {
            AudioSource.PlayClipAtPoint(BonusSound, transform.position);
        }
        StartCoroutine(DeactivateBonusCoroutine());
    }

    IEnumerator DeactivateBonusCoroutine()
    {
        yield return new WaitForSeconds(5f);
        is2XActive = false;
    }

    void AddScore(int ToBeAddedScore)
    {
        // Play sound - NULL kontrolü ekle
        if (PlayerSound != null)
        {
            if (isMagnetActive && MagnetCoinSound != null)
            {
                PlayerSound.clip = MagnetCoinSound;
            }
            else if (CoinSound != null)
            {
                PlayerSound.clip = CoinSound;
            }

            if (PlayerSound.clip != null)
            {
                PlayerSound.Play();
            }
        }

        // Create VFX
        CreateVFX(CoinCollectedVFX, transform.position + Vector3.up, transform);

        // Add score with 2X multiplier
        if (is2XActive)
        {
            ToBeAddedScore *= 2;
        }
        score += ToBeAddedScore;
    }

    void ActiveShield()
    {
        isShieldActive = true;
        if (PlayerSound != null && ShieldSound != null)
        {
            PlayerSound.PlayOneShot(ShieldSound);
        }
        CreateVFX(ShieldVFX, transform.position, transform, 5f);
        StartCoroutine(DeactiveShieldCoroutine());
    }

    IEnumerator DeactiveShieldCoroutine()
    {
        yield return new WaitForSeconds(5f);
        isShieldActive = false;
    }

    void AddHealth(int toBeAddedHealth)
    {
        Health += toBeAddedHealth;
        if (Health > maxHealth)
        {
            Health = maxHealth;
        }
        Debug.Log("Can eklendi! Yeni can: " + Health);
    }

    void CreateVFX(GameObject vfxPrefab, Vector3 position, Transform parent = null, float destroyTime = 1f)
    {
        if (vfxPrefab != null)
        {
            GameObject vfx = Instantiate(vfxPrefab, position, Quaternion.identity, parent);
            Destroy(vfx, destroyTime);
        }
    }
}