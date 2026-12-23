using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.Events;

//Have to shout out the brackeys influence
public class OptionsMenu : MonoBehaviour
{
    [Header("Volume")]
    public AudioMixer music_mxr;
    public AudioMixer sfx_mxr;
    [SerializeField] GameObject SFXSlider;
    [SerializeField] GameObject MusicSlider;
    [SerializeField] Button mainMenuButton;

    public void SetMusicVolume(float volume)
    {
        AudioManager.SetVolume(music_mxr, AudioManager.MusicVolumeKey, volume);
    }

    public void SetSFXVolume(float volume)
    {
        AudioManager.SetVolume(sfx_mxr, AudioManager.SFXVolumeKey, volume);
    }

    private void Start()
    {
        //Load in values to sliders
        SetupSlider(MusicSlider, AudioManager.SavedVolume(AudioManager.MusicVolumeKey), SetMusicVolume);
        SetupSlider(SFXSlider, AudioManager.SavedVolume(AudioManager.SFXVolumeKey), SetSFXVolume);

        if (mainMenuButton)
        {
            mainMenuButton.onClick.AddListener(Close);
        }
    }

    static void SetupSlider(GameObject sliderObject, float value, UnityAction<float> onChange)
    {
        if (!sliderObject)
        {
            return;
        }
        Slider slider = sliderObject.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.SetValueWithoutNotify(value);
        slider.onValueChanged.AddListener(onChange);
    }

    void Close()
    {
        MenuScreen screen = GetComponent<MenuScreen>();
        if (screen)
        {
            screen.CloseMenu();
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
