using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    public enum Channel
    {
        Music,
        SFX
    }

    public static event Action<Channel, float> Changed;

    [SerializeField]
    Channel channel;

    [SerializeField]
    AudioMixer mixer;

    Slider slider;

    string Key => channel == Channel.Music ? AudioManager.MusicVolumeKey : AudioManager.SFXVolumeKey;

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.onValueChanged.AddListener(OnSliderMoved);
    }

    void OnEnable()
    {
        slider.SetValueWithoutNotify(AudioManager.SavedVolume(Key));
        Changed += OnVolumeChanged;
    }

    void OnDisable()
    {
        Changed -= OnVolumeChanged;
    }

    void OnSliderMoved(float value)
    {
        AudioManager.SetVolume(mixer, Key, value);
        Changed?.Invoke(channel, value);
    }

    void OnVolumeChanged(Channel changedChannel, float value)
    {
        if (changedChannel == channel && !Mathf.Approximately(slider.value, value))
        {
            slider.SetValueWithoutNotify(value);
        }
    }
}
