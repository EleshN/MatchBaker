using System.Collections.Generic;
using UnityEngine.Audio;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance = null;

    public bool _MuteSFX { get; private set; }
    public bool _MuteMusic { get; private set; }

    [Header("Music control")]
    [SerializeField] AudioSource music;

    [SerializeField]
    private AudioSource sfxGameObject;

    [Header("Volume")]
    public AudioMixer music_mxr;
    public AudioMixer sfx_mxr;

    public const string MusicVolumeKey = "MusicVolume";
    public const string SFXVolumeKey = "SFXVolume";

    AudioMixerGroup musicGroup;
    AudioMixerGroup sfxGroup;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        musicGroup = MasterGroup(music_mxr);
        sfxGroup = MasterGroup(sfx_mxr);
        if (music && musicGroup)
        {
            music.outputAudioMixerGroup = musicGroup;
        }
        ApplyVolume(music_mxr, SavedVolume(MusicVolumeKey));
        ApplyVolume(sfx_mxr, SavedVolume(SFXVolumeKey));
    }

    static AudioMixerGroup MasterGroup(AudioMixer mixer)
    {
        if (!mixer)
        {
            return null;
        }
        AudioMixerGroup[] groups = mixer.FindMatchingGroups("Master");
        return groups.Length > 0 ? groups[0] : null;
    }

    public static float SavedVolume(string key)
    {
        return PlayerPrefs.GetFloat(key, 1f);
    }

    public static void SetVolume(AudioMixer mixer, string key, float linear)
    {
        PlayerPrefs.SetFloat(key, linear);
        ApplyVolume(mixer, linear);
    }

    public static void ApplyVolume(AudioMixer mixer, float linear)
    {
        if (mixer)
        {
            mixer.SetFloat("Volume", linear > 0.0001f ? Mathf.Log10(linear) * 20f : -80f);
        }
    }

    void RouteSFX(AudioSource source)
    {
        if (source && sfxGroup)
        {
            source.outputAudioMixerGroup = sfxGroup;
        }
    }

    public AudioSource PlaySound(Sound s, Transform t)
    {
        //print("Playing sound " + s.clip.name);
        if (s == null || !s.clip || !sfxGameObject)
        {
            return null;
        }
        AudioSource audioSource = Instantiate(sfxGameObject, t.position, Quaternion.identity);
        RouteSFX(audioSource);
        if (_MuteSFX)
        {
            audioSource.volume = 0;
        }
        s.initializeSource(audioSource);
        return (audioSource);
    }


    //Similar to the above method, plays a sound, but uses a slightly more runtime
    //  expensive coroutine and supports unscaled time.
    //  This is useful for playing sounds on pause menus and other places where time slows / stops
    public AudioSource PlaySoundUnscaledTime(Sound s, Transform t)
    {
        if (s == null || !s.clip || !sfxGameObject)
        {
            return null;
        }
        if (!_MuteSFX)
        {
            AudioSource audioSource = Instantiate(sfxGameObject, t.position, Quaternion.identity);
            RouteSFX(audioSource);
            s.initializeSource(audioSource);
            StartCoroutine(DestroyAfterUnscaledDelay(audioSource.gameObject, s.clip.length));
            return (audioSource);
        }
        else
        {
            return null;
        }
    }
    private IEnumerator DestroyAfterUnscaledDelay(GameObject g, float delay)
    {
        float startTime = Time.realtimeSinceStartup;
        while (Time.realtimeSinceStartup < startTime + delay)
        {
            yield return null; // Wait for the next frame
        }
        UnityEngine.Object.Destroy(g);
    }

    public void PlayMusic(AudioClip musicToPlay)
    {
        if (music.clip == musicToPlay && music.isPlaying)
        {
            return;
        }
        music.clip = musicToPlay;
        music.loop = true;
        music.Play();
    }

    public void PauseMusic()
    {
        music.mute = true;
    }

    public void UnPauseMusic()
    {
        music.mute = false;
    }

    public AudioClip getCurrentMusic()
    {
        return music.clip;
    }

    public void playRandomSound(List<Sound> sounds, Transform t)
    {
        //print("Playing sounds");
        Sound toPlay = sounds[UnityEngine.Random.Range(0, sounds.Count)];
        PlaySound(toPlay, t);
    }

    public void muteSFX()
    {
        _MuteSFX = true;
    }
    public void unMuteSFX()
    {
        _MuteSFX = false;
    }

    public void toggleSFXMute()
    {
        if (_MuteSFX)
        {
            unMuteSFX();
        }
        else
        {
            muteSFX();
        }
    }

    public void muteMusic()
    {
        _MuteMusic = true;
    }
    public void unMuteMusic()
    {
        _MuteMusic = false;
    }

    public void toggleMusicMute()
    {
        if (_MuteMusic)
        {
            unMuteMusic();
        }
        else
        {
            muteMusic();
        }
    }

    private void Update()
    {

    }

    /**
     *Uncomment the below if we end up using save data
     */

    //public OptionsData getOptionsData()
    //{
    //    float sfxVol;
    //    float musicVol;
    //    sfx_mxr.GetFloat("Volume", out sfxVol);
    //    music_mxr.GetFloat("Volume", out musicVol);
    //    return new OptionsData(
    //            _MuteMusic,
    //            _MuteSFX,
    //            musicVol,
    //            sfxVol,
    //            Screen.fullScreen
    //        );
    //}

    //public void calibrateOptions(OptionsData o)
    //{
    //    if (o.muteMusic)
    //    {
    //        muteMusic();
    //    }
    //    if (o.muteSFX)
    //    {
    //        muteSFX();
    //    }
    //    music_mxr.SetFloat("Volume", o.musicVolume);
    //    sfx_mxr.SetFloat("Volume", o.SFXVolume);
    //    Screen.fullScreen = o.fullScreen;
    //}
}

