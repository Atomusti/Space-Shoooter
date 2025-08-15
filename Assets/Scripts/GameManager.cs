// GameManager.cs - OBSTACLE SİSTEMİ EKLENMİŞ
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Road System")]
    [SerializeField] GameObject[] roads;
    [SerializeField] Transform Player;
    [SerializeField] Transform roadParent;
    [SerializeField] private float roadLength = 20f;
    [SerializeField] private int startRoadCount = 6;

    [Header("Collectables")]
    [SerializeField] GameObject[] collectables;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] private float minCollectableSpawnInterval = 3f;
    [SerializeField] private float maxCollectableSpawnInterval = 10f;
    [SerializeField] private float collectableSpawnDistance = 50f;
    [SerializeField] private float collectableHeight = 0.5f;

    [Header("Obstacles - Meteorlar")]
    [SerializeField] GameObject[] obstaclePrefabs; // 3 farklı meteor prefab
    [SerializeField] int[] obstacleDamages = { 1, 2, 3 }; // Her meteorun damage değeri
    [SerializeField] private float minObstacleSpawnInterval = 1.5f; // Daha sık spawn
    [SerializeField] private float maxObstacleSpawnInterval = 4f;   // Maksimum bekleme
    [SerializeField] private float obstacleSpawnDistance = 60f;    // Uzaktan spawn
    [SerializeField] private float obstacleHeight = 0f;

    [Header("Obstacle Movement")]
    [SerializeField] private float minObstacleSpeed = 4f;
    [SerializeField] private float maxObstacleSpeed = 10f;

    private PlayerController playerController;

    private void Start()
    {
        Debug.Log("GameManager başladı!");

        playerController = Player.GetComponent<PlayerController>();
        Debug.Log("Player Controller: " + (playerController != null));
        Debug.Log("Obstacle Prefabs Count: " + obstaclePrefabs.Length);
        playerController = Player.GetComponent<PlayerController>();

        // Generate initial roads
        if (roads.Length > 0)
        {
            Instantiate(roads[0], transform.position, Quaternion.identity, roadParent);
            for (int i = 0; i < startRoadCount; i++)
            {
                GenerateRoad();
            }
        }

        // Spawn sistemlerini başlat
        SpawnCollectable();
        SpawnObstacle(); // YENİ!
    }

    private void Update()
    {
        if (Player.position.z > roadLength / 2)
        {
            GenerateRoad();
        }
    }

    // ============ COLLECTABLE SYSTEM ============
    void SpawnCollectable()
    {
        if (playerController == null || playerController.isDead || !playerController.isStart)
        {
            Invoke(nameof(SpawnCollectable), 2f);
            return;
        }

        if (Random.Range(0f, 1f) < 0.7f)
        {
            SpawnCoinGroup();
        }
        else
        {
            SpawnSinglePowerUp();
        }

        float nextSpawnTime = Random.Range(minCollectableSpawnInterval, maxCollectableSpawnInterval);
        Invoke(nameof(SpawnCollectable), nextSpawnTime);
    }

    void SpawnCoinGroup()
    {
        float[] lanePositions = { -2f, 0f, 2f };
        int groupSize = Random.Range(5, 9);
        float startZ = Player.position.z + collectableSpawnDistance;

        for (int i = 0; i < groupSize; i++)
        {
            int randomLane = Random.Range(0, 3);
            float zPosition = startZ + (i * 3f);

            Vector3 coinPosition = new Vector3(
                lanePositions[randomLane],
                0.5f,
                zPosition
            );

            if (coinPrefab != null)
            {
                Instantiate(coinPrefab, coinPosition, Quaternion.identity);
            }
        }
    }

    void SpawnSinglePowerUp()
    {
        if (collectables == null || collectables.Length == 0) return;

        float[] lanePositions = { -2f, 0f, 2f };
        int randomLane = Random.Range(0, 3);

        Vector3 powerUpPosition = new Vector3(
            lanePositions[randomLane],
            collectableHeight,
            Player.position.z + collectableSpawnDistance
        );

        int powerUpIndex = Random.Range(0, collectables.Length);
        if (collectables[powerUpIndex] != null)
        {
            Instantiate(collectables[powerUpIndex], powerUpPosition, Quaternion.identity);
        }
    }

    // ============ OBSTACLE SYSTEM - YENİ! ============
    void SpawnObstacle()
    {
        Debug.Log("=== SpawnObstacle çağrıldı ===");

        // Oyun aktif mi kontrol et
        if (playerController == null)
        {
            Debug.LogError("PlayerController NULL!");
            Invoke(nameof(SpawnObstacle), 1f);
            return;
        }

        Debug.Log("PlayerController isDead: " + playerController.isDead);
        Debug.Log("PlayerController isStart: " + playerController.isStart);

        if (playerController.isDead || !playerController.isStart)
        {
            Debug.Log("Oyun aktif değil, 1 saniye bekleyip tekrar deneyeceğim");
            Invoke(nameof(SpawnObstacle), 1f);
            return;
        }

        // Obstacle prefab kontrolü
        if (obstaclePrefabs == null)
        {
            Debug.LogError("obstaclePrefabs NULL!");
            return;
        }

        if (obstaclePrefabs.Length == 0)
        {
            Debug.LogError("obstaclePrefabs BOŞ!");
            return;
        }

        Debug.Log("Obstacle Prefabs sayısı: " + obstaclePrefabs.Length);

        // %80 ihtimalle spawn et
        if (Random.Range(0f, 1f) < 0.8f)
        {
            Debug.Log("Meteor spawn edilecek!");
            SpawnSingleObstacle();
        }
        else
        {
            Debug.Log("Bu sefer meteor spawn edilmedi (şans)");
        }

        // Sonraki spawn zamanı
        float nextSpawnTime = Random.Range(minObstacleSpawnInterval, maxObstacleSpawnInterval);
        Debug.Log("Sonraki meteor spawn: " + nextSpawnTime + " saniye sonra");
        Invoke(nameof(SpawnObstacle), nextSpawnTime);
    }

    void SpawnSingleObstacle()
    {
        Debug.Log("=== SpawnSingleObstacle başladı ===");

        // Lane pozisyonları
        float[] lanePositions = { -2f, 0f, 2f };

        // Random lane seç
        int randomLane = Random.Range(0, 3);

        // Random obstacle seç
        int randomObstacle = Random.Range(0, obstaclePrefabs.Length);

        Debug.Log($"Random Lane: {randomLane}, Random Obstacle: {randomObstacle}");

        // Spawn pozisyonu
        Vector3 spawnPosition = new Vector3(
            lanePositions[randomLane],
            obstacleHeight,
            Player.transform.position.z + obstacleSpawnDistance
        );

        Debug.Log($"Spawn pozisyonu: {spawnPosition}");
        Debug.Log($"Player pozisyonu: {Player.transform.position}");

        // Obstacle spawn et
        GameObject obstacle = Instantiate(obstaclePrefabs[randomObstacle], spawnPosition, Quaternion.identity);
        Debug.Log($"Meteor spawn edildi: {obstacle.name}");

        // Obstacle ayarları
        Obstacle obstacleScript = obstacle.GetComponent<Obstacle>();
        if (obstacleScript != null)
        {
            Debug.Log("Obstacle script bulundu!");
            // Damage ayarla
            if (randomObstacle < obstacleDamages.Length)
            {
                obstacleScript.SetDamage(obstacleDamages[randomObstacle]);
                Debug.Log($"Damage ayarlandı: {obstacleDamages[randomObstacle]}");
            }

            // Random hız ayarla
            float randomSpeed = Random.Range(minObstacleSpeed, maxObstacleSpeed);
            obstacleScript.SetMoveSpeed(randomSpeed);
            Debug.Log($"Hız ayarlandı: {randomSpeed}");
        }
        else
        {
            Debug.LogError("METEOR'DA OBSTACLE SCRIPT YOK!");
        }
    }

    // ============ ROAD SYSTEM ============
    void GenerateRoad()
    {
        if (roads == null || roads.Length == 0) return;

        GameObject selectedRoad = roads[Random.Range(0, roads.Length)];
        Vector3 roadPosition = transform.position + new Vector3(0, 0, roadLength);
        Instantiate(selectedRoad, roadPosition, Quaternion.identity, roadParent);
        roadLength += 20f;
    }

    // ============ PUBLIC METHODS ============
    public void StopAllSpawning()
    {
        CancelInvoke(nameof(SpawnCollectable));
        CancelInvoke(nameof(SpawnObstacle));
    }

    public void RestartAllSpawning()
    {
        CancelInvoke(nameof(SpawnCollectable));
        CancelInvoke(nameof(SpawnObstacle));
        SpawnCollectable();
        SpawnObstacle();
    }

    public void CleanupScene()
    {
        StopAllSpawning();

        // Collectables'ları temizle
        GameObject[] existingCollectables = GameObject.FindGameObjectsWithTag("Collectable");
        foreach (GameObject collectable in existingCollectables)
        {
            Destroy(collectable);
        }

        // Obstacles'ları temizle
        GameObject[] existingObstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obstacle in existingObstacles)
        {
            Destroy(obstacle);
        }
    }

    // Zorluğu artır (oyun ilerledikçe)
    public void IncreaseDifficulty()
    {
        // Obstacle spawn aralığını azalt (daha sık)
        minObstacleSpawnInterval = Mathf.Max(0.5f, minObstacleSpawnInterval - 0.1f);
        maxObstacleSpawnInterval = Mathf.Max(2f, maxObstacleSpawnInterval - 0.2f);

        // Obstacle hızını artır
        minObstacleSpeed += 0.5f;
        maxObstacleSpeed += 0.5f;

        Debug.Log("Zorluk arttırıldı! Meteorlar daha sık ve hızlı geliyor!");
    }
}