using System;
using System.Collections;
using System.Collections.Generic;
using Enemy;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float chaseSpeed = 10;
    [SerializeField] private RuntimeAnimatorController medievalController;
    [SerializeField] private RuntimeAnimatorController antiqueController;
    [SerializeField] private RuntimeAnimatorController dinoController;
    [SerializeField] private RuntimeAnimatorController japanController;
    private Rigidbody2D _body;
    
    private List<EnemyAttackTask> _tasks;
    
    private PlayerStatus _playerStatus;

    private EnemyAttackTask _currentTask;
    private float _currentSafeWindowTimer;
    private float _currentTaskCompletedDelay;
    private bool _isAttackInitiated = false;
    private bool _isCheckingTask = false;
    private bool _isChasing = false;
    private EnemyMessage _enemyMessage;
    private float _localScaleX;
    private Animator _animator;

    private void Awake()
    {
        _localScaleX = transform.localScale.x;
        _body = GetComponent<Rigidbody2D>();
        _playerStatus = FindFirstObjectByType<PlayerStatus>();
        _tasks = new List<EnemyAttackTask> { new DontLookEnemyTask(_playerStatus), new HideEnemyTask(_playerStatus, _body), new FlashlightOffEnemyTask(_playerStatus), new SafeEnemyTask(_playerStatus), new DontMoveEnemyTask(_playerStatus) };//, , new PlugEarsEnemyTask(_playerStatus), };
        _enemyMessage = GetComponentInChildren<EnemyMessage>();
        _animator = GetComponent<Animator>();
        switch (_playerStatus.GetCurrentPlayerArea())
        {
            case PlayerStatus.Area.Medieval:
                _animator.runtimeAnimatorController = medievalController;
                break;
            case PlayerStatus.Area.Antique:
                _animator.runtimeAnimatorController = antiqueController;
                break;
            case PlayerStatus.Area.Dino:
                _animator.runtimeAnimatorController = dinoController;
                break;
            case PlayerStatus.Area.Japan:
                _animator.runtimeAnimatorController = japanController;
                break;
        }
        StartCoroutine(InitiateAttack());
    }
    

    private void Update()
    {
        if(!_isAttackInitiated) return;
        transform.localScale = new Vector3(_playerStatus.GetPlayerPosition().x - _body.position.x < 0 ? 1 * _localScaleX : -1 * _localScaleX,
                                    transform.localScale.y, transform.localScale.z);
        _enemyMessage.isVisible = true;
        if (_isCheckingTask)
        {
            if (_currentTaskCompletedDelay > 0.0f)
            {
                _currentTaskCompletedDelay -= Time.deltaTime;
                if (!_currentTask.IsTaskCompleted())
                {
                    Debug.Log("task not completed ;)");
                    _isChasing = true;
                    _isCheckingTask = false;
                }
            }
            else
            {
                Debug.Log("task completed");
                _isCheckingTask = false;
                _enemyMessage.isVisible = false;
                Destroy(gameObject);
            }
        }

        if (_isChasing)
        {
            Vector2 directionToPlayer = (_playerStatus.transform.position - transform.position).normalized;
            _body.linearVelocity = directionToPlayer * chaseSpeed;
        }
    }

    private IEnumerator InitiateAttack()
    {
        _currentTask = GetRandomAttackTask();
        _currentSafeWindowTimer = _currentTask.GetSafeWindowTime();
        Vector2 taskCompletedDelayBounds = _currentTask.GetTaskCompletedDelayBounds();
        _currentTaskCompletedDelay = Random.Range(taskCompletedDelayBounds.x, taskCompletedDelayBounds.y);
        
        _enemyMessage.SetText(_currentTask.GetMessage());
        
        _isAttackInitiated = true;
        _isCheckingTask = false;
        Debug.Log("task:" + _currentTask +" initiated, taskCompletedDelay: " + _currentTaskCompletedDelay);
        
        yield return new WaitForSeconds(_currentSafeWindowTimer);
        _isCheckingTask = true;
        Debug.Log("safe window closed");

    }

    private EnemyAttackTask GetRandomAttackTask()
    {
        return _tasks[Random.Range(0, _tasks.Count)];
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerMovement playerMovement = collision.GetComponent<PlayerMovement>();
        if(playerMovement)
        {
            _enemyMessage.isVisible = false;
            Zegar zegar = FindFirstObjectByType<Zegar>();
            if(zegar) zegar.AddHours(2);
            StartCoroutine(DestroyWithDelay());
        }
    }

    private IEnumerator DestroyWithDelay()
    {
        _enemyMessage.SetText("+2h");
        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<AudioSource>().volume = 0;
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
