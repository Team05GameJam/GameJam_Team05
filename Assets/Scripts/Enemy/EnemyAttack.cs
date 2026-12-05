using System;
using System.Collections;
using System.Collections.Generic;
using Enemy;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyAttack : MonoBehaviour
{
    private List<EnemyAttackTask> _tasks;

    private EnemyAttackTask _currentTask;
    private float _currentSafeWindowTimer;
    private float _currentTaskCompletedDelay;
    private bool _isAttackInitiated = false;
    private bool _isCheckingTask = false;
    private bool _isChasing = false;

    private void Awake()
    {
        _tasks = new List<EnemyAttackTask> {new DontLookEnemyTask(), new FlashlightOffEnemyTask(),
                                            new PlugEarsEnemyTask(), new HideEnemyTask(), new SafeEnemyTask()};
        StartCoroutine(InitiateAttack());
    }

    private void Update()
    {
        if(!_isAttackInitiated) return;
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
            }
        }
    }

    private IEnumerator InitiateAttack()
    {
        _currentTask = GetRandomAttackTask();
        _currentSafeWindowTimer = _currentTask.GetSafeWindowTime();
        Vector2 taskCompletedDelayBounds = _currentTask.GetTaskCompletedDelayBounds();
        _currentTaskCompletedDelay = Random.Range(taskCompletedDelayBounds.x, taskCompletedDelayBounds.y);
        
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
}
