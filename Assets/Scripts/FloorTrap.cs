using System;
using System.Collections;
using UnityEngine;

public class FloorTrap : MonoBehaviour
{
    [SerializeField] private int minutesToAdd;
    [SerializeField] private float activeTime = 5;
    [SerializeField] private float inactiveTime = 3;
    
    [SerializeField] private ParticleSystem particleSystem;

    private float timeToEnable = 2;
    private SpriteRenderer spriteRenderer;
    private Collider2D trapCollider;
    private Zegar zegar;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        trapCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        zegar = FindAnyObjectByType<Zegar>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            particleSystem.Play();
            //zegar.AddMinutes(minutesToAdd);
            
            FindAnyObjectByType<PlayerMovement>().DisableControl();
            Invoke("EnableControl", timeToEnable);
        }
    }

    private void OnEnable()
    {
        StartCoroutine(VisibleLoop());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator VisibleLoop()
    {
        bool isActive = true;
        
        while (true)
        {
            SetState(isActive);
            float waitTime = isActive ? activeTime : inactiveTime;
            yield return new WaitForSeconds(waitTime);
            isActive = !isActive;
        }
    }

    private void SetState(bool isActive)
    {
        spriteRenderer.enabled = isActive;
        trapCollider.enabled = isActive;
    }

    private void EnableControl()
    {
        FindAnyObjectByType<PlayerMovement>().EnableControl();
        Destroy(gameObject);
    }
}
