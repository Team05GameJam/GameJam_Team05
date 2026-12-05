using UnityEngine;

public class ScreenSizes : MonoBehaviour
{
    void Start()
    {
        Screen.SetResolution(1920, 1080, Screen.fullScreen);
    }

    public void Fullscreen(bool toggled)
    {
        Screen.fullScreen = toggled;
    }

    public void Resolution(int index)
    {
        switch (index)
        {
            case 0:
                Screen.SetResolution(2560, 1440, Screen.fullScreen);
                break;

            case 1:
                Screen.SetResolution(1920, 1080, Screen.fullScreen);
                break;

            case 2:
                Screen.SetResolution(1280, 720, Screen.fullScreen);
                break;
        }
    }
   



}
