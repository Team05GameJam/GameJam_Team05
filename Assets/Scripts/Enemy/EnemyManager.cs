using System;
using UnityEngine;
using Random = UnityEngine.Random;


public class EnemyManager : MonoBehaviour
{
    [SerializeField] private Vector2 enemySpawnRateBounds;
    [SerializeField] private float spawnRadius = 8f;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int StartingHour = 20;
    [SerializeField] private int PeakAggressionHour = 24;
    private PlayerStatus _playerStatusComponent;
    private float _currentSpawnTimer;

    public void Awake()
    {
        _playerStatusComponent = FindFirstObjectByType<PlayerStatus>();
        _currentSpawnTimer = Random.Range(enemySpawnRateBounds.x, enemySpawnRateBounds.y);
    }

    public void Update()
    {
        if (_currentSpawnTimer > 0f)
        {
            _currentSpawnTimer -= Time.deltaTime;
        }
        else
        {
            SpawnEnemy();
            _currentSpawnTimer = Random.Range(enemySpawnRateBounds.x, enemySpawnRateBounds.y);
        }
    }

    private void SpawnEnemy()
    {
        Vector2 spawnPoint = _playerStatusComponent.GetPlayerPosition() + (spawnRadius * Random.insideUnitCircle);
        Instantiate(enemyPrefab,  spawnPoint, Quaternion.identity);
    }
}
