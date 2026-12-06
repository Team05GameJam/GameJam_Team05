using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;


public class EnemyManager : MonoBehaviour
{
    [SerializeField] private Vector2 enemySpawnDelayBounds;
    [SerializeField] private Vector2 minEnemySpawnDelayBounds;
    [SerializeField] private float spawnDelayDecrease = 1f;
    [SerializeField] private float spawnRadius = 8f;
    [SerializeField] private GameObject enemyPrefab;
    private PlayerStatus _playerStatusComponent;
    private Zegar _zegar;
    private PolygonCollider2D _spawnArea;
    private Vector2 _currentSpawnDelayBounds;
    private float _currentSpawnTimer;

    public void Awake()
    {
        _playerStatusComponent = FindFirstObjectByType<PlayerStatus>();
        _currentSpawnDelayBounds = enemySpawnDelayBounds;
        _currentSpawnTimer = Random.Range(_currentSpawnDelayBounds.x, _currentSpawnDelayBounds.y);
        _spawnArea = GetComponentInChildren<PolygonCollider2D>();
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
            _currentSpawnTimer = Random.Range(_currentSpawnDelayBounds.x, _currentSpawnDelayBounds.y);
        }
    }

    private void SpawnEnemy()
    {
        Vector2 playerPos = _playerStatusComponent.GetPlayerPosition();
        Vector2 spawnPoint = playerPos + (spawnRadius * Random.insideUnitCircle);
        
        //while ((spawnPoint - playerPos).magnitude < 1.5f && !_spawnArea.OverlapPoint(spawnPoint))
        while (!_spawnArea.OverlapPoint(spawnPoint))
        {
            spawnPoint = playerPos + (spawnRadius * Random.insideUnitCircle);
        }
        Instantiate(enemyPrefab,  spawnPoint, Quaternion.identity);
    }
    
    private void OnHourChange(int hours)
    {
        _currentSpawnDelayBounds = new Vector2(Mathf.Clamp(_currentSpawnDelayBounds.x - (spawnDelayDecrease * hours), minEnemySpawnDelayBounds.x, enemySpawnDelayBounds.x) , 
            Mathf.Clamp(_currentSpawnDelayBounds.y - (spawnDelayDecrease * hours), minEnemySpawnDelayBounds.y, enemySpawnDelayBounds.y));
        Debug.Log("Current Spawn Delay Bounds: " + _currentSpawnDelayBounds);
    }

    public void SetClock(Zegar zegar)
    {
        _zegar = zegar;
        if (_zegar) _zegar.OnHourChanged += OnHourChange;
        else
        {
            Debug.LogWarning("No Zegar Found");
        }
    }
}
