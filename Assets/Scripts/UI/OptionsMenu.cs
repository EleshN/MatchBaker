using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.EventSystems;

//Have to shout out the brackeys influence
public class OptionsMenu : MonoBehaviour
{
    [Header("Volume")]
    public AudioMixer music_mxr;
    public AudioMixer sfx_mxr;
    [SerializeField] GameObject SFXSlider;
    [SerializeField] GameObject MusicSlider;

    public void SetMusicVolume(float volume)
    {
        music_mxr.SetFloat("Volume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        sfx_mxr.SetFloat("Volume", volume);
    }

    private void Start()
    {
        //Load in values to sliders
        float musicVolume;
        music_mxr.GetFloat("Volume", out musicVolume);
        MusicSlider.GetComponent<Slider>().value = musicVolume;

        float sfxVolume;
        sfx_mxr.GetFloat("Volume", out sfxVolume);
        SFXSlider.GetComponent<Slider>().value = sfxVolume;
    }
}
