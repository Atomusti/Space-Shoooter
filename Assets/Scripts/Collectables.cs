using UnityEngine;
using DG.Tweening;

public class Collectables : MonoBehaviour
{
    [Header("Collectable Settings")]
    public CollectablesEnum CollectablesEnum;
    public int ToBeAddedHealth = 1;
    public int ToBeAddedScore = 10;
    public int ToBeAddedSpeed = 2;

    [Header("Magnet Settings")]
    [SerializeField] private float magnetRange = 8f;
    [SerializeField] private float magnetSpeed = 0.35f;
    [SerializeField] private Vector3 magnetOffset = new Vector3(0, 1, 0);

    [Header("Visual Effects")]
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private float bobHeight = 0.5f;
    [SerializeField] private float bobSpeed = 2f;

    // Cached references for better performance
    private GameObject Player;
    private PlayerController playerController;
    private Vector3 startPosition;

    private void Start()
    {
        // Cache player reference once at start
        Player = GameObject.FindWithTag("Player");
        if (Player != null)
        {
            playerController = Player.GetComponent<PlayerController>();
        }

        // Store starting position for bobbing effect
        startPosition = transform.position;

        // Add visual effects based on type
        AddVisualEffects();
    }

    private void Update()
    {
        // Add rotation and bobbing for visual appeal
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        // Bobbing effect
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        // FIXED: Magnet works for ALL collectables, not just coins
        HandleMagnetEffect();
    }

    private void HandleMagnetEffect()
    {
        if (Player == null || playerController == null) return;

        // Check if magnet is active and player is close enough
        if (playerController.isMagnetActive)
        {
            float distanceToPlayer = Vector3.Distance(Player.transform.position, transform.position);

            if (distanceToPlayer < magnetRange)
            {
                // Move towards player with smooth animation
                Vector3 targetPosition = Player.transform.position + magnetOffset;
                transform.DOMove(targetPosition, magnetSpeed);
            }
        }
    }

    private void AddVisualEffects()
    {
        // Add different visual effects based on collectable type
        switch (CollectablesEnum)
        {
            case CollectablesEnum.Coin:
                rotationSpeed = 100f; // Faster rotation for coins
                break;
            case CollectablesEnum.Shield:
                rotationSpeed = 30f; // Slower rotation for shield
                bobHeight = 0.3f; // Less bobbing for shield
                break;
            case CollectablesEnum.Score2X:
                rotationSpeed = 80f; // Medium rotation for 2X
                bobSpeed = 3f; // Faster bobbing for attention
                break;
            case CollectablesEnum.Health:
                rotationSpeed = 40f; // Slow rotation for health
                bobHeight = 0.2f; // Subtle bobbing for health
                break;
            case CollectablesEnum.SpeedUp:
                rotationSpeed = 120f; // Fast rotation for speed
                bobSpeed = 4f; // Very fast bobbing for speed
                break;
            case CollectablesEnum.Magnet:
                rotationSpeed = 60f; // Medium rotation for magnet
                bobHeight = 0.4f; // Medium bobbing for magnet
                break;
        }
    }

    // FIXED: Better obstacle collision handling
    private void OnTriggerEnter(Collider other)
    {
        // If collectable spawns inside obstacle, destroy the obstacle
        if (other.gameObject.CompareTag("Obstacle"))
        {
            Destroy(other.gameObject);
        }

        // Handle player collection
        if (other.gameObject.CompareTag("Player"))
        {
            // Stop any ongoing DOTween animations
            transform.DOKill();
        }
    }

    // Optional: Add cleanup when collectable is destroyed
    private void OnDestroy()
    {
        // Stop any ongoing DOTween animations to prevent memory leaks
        transform.DOKill();
    }

    // Public method to set collectable values dynamically
    public void SetCollectableValues(int health = 1, int score = 10, int speed = 2)
    {
        ToBeAddedHealth = health;
        ToBeAddedScore = score;
        ToBeAddedSpeed = speed;
    }
}