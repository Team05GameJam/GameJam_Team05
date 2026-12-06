using System;
using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;

public class EnemyMessage : MonoBehaviour
{
    [SerializeField] private float flickerFrequency = 0.1f;
    public bool isVisible = false;
    private float _currentFlickerTime;
    [SerializeField ]private GameObject text;

    private void Awake()
    {
        _currentFlickerTime = flickerFrequency;
    }

    // Update is called once per frame
    void Update()
    {
        if(isVisible)
        {
            if (_currentFlickerTime < 0)
            {
                _currentFlickerTime = flickerFrequency;
                if(text.activeSelf) text.SetActive(false);
                else text.SetActive(true);
            }
            else
            {
                _currentFlickerTime -= Time.deltaTime;
            }
        }
        else text.SetActive(false);
    }

    public void SetText(string message)
    {
        TMP_Text tmp = GetComponentInChildren<TMP_Text>();
        tmp.text = message;
    }
}
