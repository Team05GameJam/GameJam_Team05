using UnityEngine;
using UnityEngine.UI;

public class Audio : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;


    private void Start()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("Volume", 0.5f);
    }

    private void OnEnable()
    {
        float volume = PlayerPrefs.GetFloat("Volume", 0.5f);

        AudioListener.volume = volume;
        volumeSlider.SetValueWithoutNotify(volume);
    }

    public void Volume(float value)
    {
        AudioListener.volume = value;

        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();
    }
}