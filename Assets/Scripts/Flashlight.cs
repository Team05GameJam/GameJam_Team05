using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class Flashlight : MonoBehaviour
{
    [SerializeField] private float lightIntensityOn = 5;

    private float lightIntensityOff = 0;
    private Light2D flashlightLight;
    private bool bLightOn;
    
    void Start()
    {
        flashlightLight = FindAnyObjectByType<Light2D>();
        flashlightLight.intensity = 0;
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
    }

    public bool IsFlashlightOn()
    {
        return bLightOn;
    }
}
