using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class Flashlight : MonoBehaviour
{
    [SerializeField] private float lightIntensityOn = 5;
    [SerializeField] private Light2D flashlightLight;

    private float lightIntensityOff = 0;
    private bool bLightOn;

    private PlayerMovement _playerMovement;
    private Rigidbody2D _playerRB;
    
    private  AudioSource _audioSource;
    [SerializeField] private AudioClip _flashlightSound;
    
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        flashlightLight.intensity = 0;
        _playerMovement = GetComponent<PlayerMovement>();
        _playerRB = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (_playerMovement.Orientation.x > 0)
        {
            flashlightLight.transform.rotation = Quaternion.Euler(0, 0, -90);
            flashlightLight.transform.position = _playerRB.position + new Vector2(0.08f, -0.2f);
        }
        else if (_playerMovement.Orientation.x < 0)
        {
            flashlightLight.transform.rotation = Quaternion.Euler(0, 0, 90);
            flashlightLight.transform.position = _playerRB.position + new Vector2(-0.08f, -0.2f);
        }
        else if (_playerMovement.Orientation.y > 0)
        {
            flashlightLight.transform.rotation = Quaternion.Euler(0, 0, 0);
            flashlightLight.transform.position = _playerRB.position + new Vector2(-0.28f, -0.29f);
        }
        else if (_playerMovement.Orientation.y < 0)
        {
            flashlightLight.transform.rotation = Quaternion.Euler(0, 0, 180);
            flashlightLight.transform.position = _playerRB.position + new Vector2(-0.3f, -0.29f);

        }
    }

    public void TurnFlashlight(InputAction.CallbackContext context)
    {
        if (bLightOn)
        {
            flashlightLight.intensity = lightIntensityOff;
            bLightOn = false;
        }
        else
        {
            flashlightLight.intensity = lightIntensityOn;
            bLightOn = true;
        }
        _audioSource.PlayOneShot(_flashlightSound);
    }

    public bool IsFlashlightOn()
    {
        return bLightOn;
    }
}
