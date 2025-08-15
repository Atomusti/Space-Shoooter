using UnityEngine;

public class Road : MonoBehaviour
{
    [Header("Road Settings")]
    [SerializeField] private float destroyDistance = 25f;
    [SerializeField] private bool enableOptimization = true;
    // Cached player reference for better performance
    private GameObject Player;
    private Transform playerTransform;
    // Optimization variables
    private float lastCheckTime = 0f;
    private float checkInterval = 0.5f; // Check every 0.5 seconds instead of every frame
    void Start()
    {
        // Cache player reference once at start for better performance
        Player = GameObject.FindGameObjectWithTag("Player");
        if (Player != null)
        {
            playerTransform = Player.transform;
        }
        else
        {
            Debug.LogWarning("Player not found! Make sure player has 'Player' tag.");
        }
    }
    void Update()
    {
        if (playerTransform == null) return;
        // Performance optimization: Check distance less frequently
        if (enableOptimization)
        {
            if (Time.time - lastCheckTime < checkInterval)
                return;
            lastCheckTime = Time.time;
        }
        CheckIfShouldDestroy();
    }
    private void CheckIfShouldDestroy()
    {
        // Calculate distance between player and this road segment
        float distanceFromPlayer = playerTransform.position.z - transform.position.z;
        // If road is too far behind the player, destroy it
        if (distanceFromPlayer > destroyDistance)
        {
            DestroyRoad();
        }
    }
    private void DestroyRoad()
    {
        // Optional: Add some cleanup here if needed
        // For example, destroy any child objects, stop particles, etc.
        // Clean up any child objects that might have references
        Transform[] children = GetComponentsInChildren<Transform>();
        foreach (Transform child in children)
        {
            if (child != transform) // Don't destroy self yet
            {
                // Stop any ongoing animations or effects
                if (child.GetComponent<Animation>() != null)
                    child.GetComponent<Animation>().Stop();
            }
        }
        Destroy(gameObject);
    }
    // Optional: Visual debugging in Scene view
    private void OnDrawGizmos()
    {
        if (playerTransform != null)
        {
            // Draw a line showing the destroy distance
            Gizmos.color = Color.red;
            Vector3 destroyLine = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z + destroyDistance);
            Gizmos.DrawLine(transform.position + Vector3.up, destroyLine);
            // Draw distance text (only visible in Scene view)
            float currentDistance = playerTransform.position.z - transform.position.z;
            Gizmos.color = currentDistance > destroyDistance * 0.8f ? Color.red : Color.green;
            Gizmos.DrawSphere(transform.position + Vector3.up * 2f, 0.5f);
        }
    }
    // Public method to set custom destroy distance
    public void SetDestroyDistance(float newDistance)
    {
        destroyDistance = newDistance;
    }
    // Public method to get current distance from player
    public float GetDistanceFromPlayer()
    {
        if (playerTransform == null) return 0f;
        return playerTransform.position.z - transform.position.z;
    }
}