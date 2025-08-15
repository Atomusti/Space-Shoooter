using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Obstacle Settings")]
    [Tooltip("Damage dealt to player when hit")]
    public int damage = 1;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private bool moveTowardsPlayer = true;

    [Header("Visual Effects")]
    [SerializeField] private GameObject hitVFX;
    [SerializeField] private GameObject destroyVFX;

    [Header("Audio")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip destroySound;

    [Header("Obstacle Behavior")]
    [SerializeField] private bool canBeDestroyed = true;
    [SerializeField] private bool rotateObstacle = true; // Meteorlar i�in true yap
    [SerializeField] private float rotationSpeed = 100f; // Daha h�zl� d�nd�r

    private bool hasBeenHit = false;
    private GameObject player;

    void Start()
    {
        Debug.Log($"=== OBSTACLE START ===");
        Debug.Log($"Obstacle Name: {gameObject.name}");
        Debug.Log($"Position: {transform.position}");
        Debug.Log($"Damage: {damage}");

        // Damage kontrol�
        if (damage <= 0) damage = 1;

        // Player'� bul
        player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            Debug.Log($"Player bulundu: {player.name}");
        }
        else
        {
            Debug.LogError("PLAYER BULUNAMADI! Player'�n 'Player' tag'i oldu�undan emin ol!");
        }

        // Random hareket h�z� (GameManager'dan gelen h�zla override edilebilir)
        if (moveSpeed <= 0)
        {
            moveSpeed = Random.Range(3f, 8f);
        }

        Debug.Log($"Move Speed: {moveSpeed}");

        // COLLIDER KONTROL� - �OK �NEML�!
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogError("METEOR'DA COLLIDER YOK! Mutlaka Collider ekle!");
        }
        else
        {
            Debug.Log($"Collider var: {col.GetType().Name}");
            Debug.Log($"IsTrigger: {col.isTrigger}");

            // Meteor i�in Collider ayarlar�
            if (col.isTrigger)
            {
                Debug.LogWarning("METEOR COLLIDER TRIGGER MODUNDA! Normal collision i�in IsTrigger = false olmal�!");
                col.isTrigger = false; // Trigger'� kapat, normal collision kullan
            }
        }

        // RIGIDBODY KONTROL�
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogWarning("Meteor'da Rigidbody yok, ekleniyor...");
            rb = gameObject.AddComponent<Rigidbody>();
        }

        // Meteor i�in Rigidbody ayarlar�
        rb.isKinematic = false; // Fizik etkin
        rb.useGravity = false;  // Yer�ekimi kapal� (uzayda)
        rb.linearDamping = 0f;          // S�rt�nme yok
        rb.angularDamping = 0f;   // A��sal s�rt�nme yok

        Debug.Log($"Rigidbody ayarlar�: Kinematic={rb.isKinematic}, Gravity={rb.useGravity}");
    }

    void Update()
    {
        // METEOR HAREKET�
        if (moveTowardsPlayer && player != null)
        {
            // Oyuncuya do�ru hareket et (Z ekseninde)
            transform.Translate(Vector3.back * moveSpeed * Time.deltaTime, Space.World);
        }

        // D�ND�RME EFEKT� - Meteorlar i�in
        if (rotateObstacle)
        {
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
            transform.Rotate(Vector3.right * rotationSpeed * 0.5f * Time.deltaTime);
        }

        // Oyuncunun gerisinde kal�rsa yok et (Performance)
        if (player != null && transform.position.z < player.transform.position.z - 15f)
        {
            Debug.Log("Meteor oyuncunun gerisinde kald�, yok ediliyor...");
            Destroy(gameObject);
        }
    }

    // COLLISION DETECTION - Ana method
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"=== COLLISION DETECTED ===");
        Debug.Log($"Collided with: {collision.gameObject.name}");
        Debug.Log($"Collided tag: {collision.gameObject.tag}");
        Debug.Log($"Has been hit: {hasBeenHit}");

        if (collision.gameObject.CompareTag("Player") && !hasBeenHit)
        {
            Debug.Log("PLAYER �LE �ARPI�MA TESP�T ED�LD�!");
            hasBeenHit = true;

            // Player'a hasar ver (PlayerController'da i�lenecek)
            PlayerController playerController = collision.gameObject.GetComponent<PlayerController>();
            if (playerController != null)
            {
                Debug.Log($"PlayerController bulundu, hasar veriliyor: {damage}");

                // Efektleri �al
                PlayHitEffects();

                // E�er shield yoksa meteor yok olsun
                if (!playerController.isShieldActive)
                {
                    Debug.Log("Shield yok, meteor yok ediliyor...");
                    DestroyObstacle();
                }
                else
                {
                    Debug.Log("Shield aktif, meteor shield taraf�ndan yok edilecek");
                }
            }
            else
            {
                Debug.LogError("PlayerController BULUNAMADI!");
            }
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player collision ama hasBeenHit = true, ignore ediliyor");
        }
        else
        {
            Debug.Log("Player de�il, ignore ediliyor: " + collision.gameObject.tag);
        }
    }

    // BACKUP: E�er Collision �al��mazsa Trigger'� dene
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"TRIGGER: {other.gameObject.name} ({other.gameObject.tag})");

        if (other.CompareTag("Player") && !hasBeenHit)
        {
            Debug.Log("TRIGGER ile Player collision!");
            hasBeenHit = true;
            PlayHitEffects();
            DestroyObstacle();
        }
    }

    private void PlayHitEffects()
    {
        Debug.Log("Hit effects �al�yor...");

        // Hit VFX
        if (hitVFX != null)
        {
            GameObject vfx = Instantiate(hitVFX, transform.position, Quaternion.identity);
            Destroy(vfx, 2f);
            Debug.Log("Hit VFX spawn edildi");
        }

        // Hit sound
        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position, 0.7f);
            Debug.Log("Hit sound �al�nd�");
        }
    }

    public void DestroyObstacle()
    {
        Debug.Log("DestroyObstacle �a�r�ld�");

        // Destroy effects
        if (destroyVFX != null)
        {
            GameObject vfx = Instantiate(destroyVFX, transform.position, Quaternion.identity);
            Destroy(vfx, 2f);
            Debug.Log("Destroy VFX spawn edildi");
        }

        if (destroySound != null)
        {
            AudioSource.PlayClipAtPoint(destroySound, transform.position, 0.7f);
            Debug.Log("Destroy sound �al�nd�");
        }

        Debug.Log("Meteor yok ediliyor!");
        Destroy(gameObject);
    }

    // Public metodlar - GameManager i�in
    public void SetDamage(int newDamage)
    {
        damage = Mathf.Max(1, newDamage);
        Debug.Log($"Damage ayarland�: {damage}");
    }

    public void SetMoveSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
        Debug.Log($"Move speed ayarland�: {moveSpeed}");
    }

    public bool CanBeDestroyed()
    {
        return canBeDestroyed;
    }

    // DEBUG: Scene view'da g�rsel debug
    private void OnDrawGizmosSelected()
    {
        // Damage range g�ster
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1f);

        // Movement direction g�ster
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, Vector3.back * 3f);

#if UNITY_EDITOR
        // Damage bilgisi g�ster
        UnityEditor.Handles.Label(transform.position + Vector3.up * 2f, $"Damage: {damage}\nSpeed: {moveSpeed}");
#endif
    }
}