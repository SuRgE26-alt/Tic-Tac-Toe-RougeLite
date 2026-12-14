using UnityEngine;
using UnityEngine.Audio;

public class SoundMixerManager : MonoBehaviour
{
    [SerializeField] AudioMixer _audioMixer;

    public void SetMasterVolume(float level)
    {
        //_audioMixer.SetFloat("masterVolume", level);
        _audioMixer.SetFloat("masterVolume", Mathf.Log10(level) * 20);
    }

    public void SetMusicVolume(float level)
    {
        //_audioMixer.SetFloat("musicVolume", level);
        _audioMixer.SetFloat("musicVolume", Mathf.Log10(level) * 20);
    }

    public void SetSFXVolume(float level)
    {
        //_audioMixer.SetFloat("soundFXVolume", level);
        _audioMixer.SetFloat("soundFXVolume", Mathf.Log10(level) * 20);
    }
}
