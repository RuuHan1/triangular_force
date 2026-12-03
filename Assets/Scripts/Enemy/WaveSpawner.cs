using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct EnemySpawnEntry
{
    public string enemyName;
    public Enemy prefab;
    [Range(0f, 100f)] public float spawnWeight; // Çıkma ihtimali ağırlığı
    public float unlockTime;                    // Bu düşmanın oyuna dahil olacağı saniye
}

public class WaveSpawner : MonoBehaviour
{
    [Header("Referanslar")]
    [SerializeField] private Transform _baseTarget;        // Alttaki üs objesi
    [SerializeField] private Transform _topLeftSpawnPoint; // Ters üçgenin sol üst köşesi
    [SerializeField] private Transform _topRightSpawnPoint;// Ters üçgenin sağ üst köşesi

    [Header("Düşman Havuzu")]
    [SerializeField] private List<EnemySpawnEntry> _enemyTypes = new List<EnemySpawnEntry>();

    [Header("Zamanlama ve Zorluk Artışı")]
    [SerializeField] private float _initialSpawnInterval = 2.2f; // Başlangıçta kaç saniyede bir düşman doğacak
    [SerializeField] private float _minSpawnInterval = 0.55f;    // En hızlı doğma sınırı
    [SerializeField] private float _difficultyRampDuration = 120f; // Maksimum zorluğa ulaşma süresi (saniye)

    [Header("İstatistik Ölçekleme (Zamanla Artış)")]
    [SerializeField] private float _maxHealthMultiplier = 2.0f;  // Süre sonunda düşman canı 2 katına çıkar
    [SerializeField] private float _maxSpeedMultiplier = 1.5f;   // Süre sonunda düşman hızı 1.5 katına çıkar

    private float _elapsedTime;
    private float _spawnTimer;
    private bool _isGameOver;
    private Coroutine _spawnCoroutine;
    private void OnEnable()
    {
        _isGameOver = false;
        _elapsedTime = 0f;
        _spawnTimer = 0.2f;
        BaseController.OnGameOver += HandleGameOver;
    }
    private void OnDisable()
    {
        BaseController.OnGameOver -= HandleGameOver;
    }

    private void Start()
    {
        // Oyun başlar başlamaz ilk düşmanı hemen üret
        _spawnTimer = 0.2f;
    }

    private void Update()
    {
        if (_isGameOver || _enemyTypes.Count == 0 || _baseTarget == null)
            return;

        _elapsedTime += Time.deltaTime;
        _spawnTimer -= Time.deltaTime;

        if (_spawnTimer <= 0f)
        {
            SpawnEnemy();

            // Geçen süreye göre doğma aralığını daralt (0.0 -> 1.0)
            float difficultyProgress = Mathf.Clamp01(_elapsedTime / _difficultyRampDuration);
            float currentInterval = Mathf.Lerp(_initialSpawnInterval, _minSpawnInterval, difficultyProgress);

            // Doğma zamanına %15 rastgelelik ekle ki ritim mekanik durmasın
            _spawnTimer = currentInterval * UnityEngine.Random.Range(0.85f, 1.15f);
        }
    }

    private void SpawnEnemy()
    {
        Enemy selectedPrefab = GetWeightedRandomEnemy();
        if (selectedPrefab == null) return;

        // Ters üçgenin sol üst ve sağ üst köşeleri arasında rastgele bir nokta seç
        float t = UnityEngine.Random.Range(0.05f, 0.95f); // Köşelere tam yapışmaması için %5 pay bırak
        Vector2 spawnPos = Vector2.Lerp(_topLeftSpawnPoint.position, _topRightSpawnPoint.position, t);

        Enemy newEnemy = Instantiate(selectedPrefab, spawnPos, Quaternion.identity);

        // Zorluk ilerlemesine göre can ve hız çarpanlarını hesapla
        float progress = Mathf.Clamp01(_elapsedTime / _difficultyRampDuration);
        float hpMult = Mathf.Lerp(1f, _maxHealthMultiplier, progress);
        float speedMult = Mathf.Lerp(1f, _maxSpeedMultiplier, progress);

        newEnemy.Initialize(_baseTarget, hpMult, speedMult);
    }

    private Enemy GetWeightedRandomEnemy()
    {
        float totalWeight = 0f;

        for (int i = 0; i < _enemyTypes.Count; i++)
        {
            if (_elapsedTime >= _enemyTypes[i].unlockTime)
            {
                totalWeight += _enemyTypes[i].spawnWeight;
            }
        }

        if (totalWeight <= 0f) return null;

        float randomRoll = UnityEngine.Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < _enemyTypes.Count; i++)
        {
            if (_elapsedTime < _enemyTypes[i].unlockTime) continue;

            cumulative += _enemyTypes[i].spawnWeight;
            if (randomRoll <= cumulative)
            {
                return _enemyTypes[i].prefab;
            }
        }

        return _enemyTypes[0].prefab;
    }

    private void HandleGameOver()
    {
        _isGameOver = true;
    }

    // Scene ekranında spawn çizgisini görsel olarak görmek için
    private void OnDrawGizmos()
    {
        if (_topLeftSpawnPoint != null && _topRightSpawnPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(_topLeftSpawnPoint.position, _topRightSpawnPoint.position);
        }
    }
}