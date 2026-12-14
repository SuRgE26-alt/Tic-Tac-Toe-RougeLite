using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class SoundFXManager : MonoBehaviour
{
    public static SoundFXManager _instance;

    [SerializeField] private AudioSource _soundFXObject;

    private void Awake()
    {
        if(_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySoundFXClip(AudioResource audioclip, Transform spawnTransform, float volume)
    {
        //spawn in gameObject
        AudioSource audioSource = Instantiate(_soundFXObject, spawnTransform.position, Quaternion.identity);

        //assign audioClip
        audioSource.resource = audioclip;

        //assign volume
        audioSource.volume = volume;

        //play sound
        audioSource.Play();

        StartCoroutine(DestroyAfterSound(audioSource));
    }

    private IEnumerator DestroyAfterSound(AudioSource audioSource)
    {
        yield return new WaitWhile(() => audioSource.isPlaying);

        Destroy(audioSource.gameObject);
    }

    public void PlayRandomSoundFXClip(AudioClip[] audioclip, Transform spawnTransform, float volume)
    {
        //assign random range
        int rand = Random.Range(0, audioclip.Length);

        //spawn in gameObject
        AudioSource audioSource = Instantiate(_soundFXObject, spawnTransform.position, Quaternion.identity);

        //assign audioClip
        audioSource.clip = audioclip[rand];

        //assign volume
        audioSource.volume = volume;

        //play sound
        audioSource.Play();

        //get length of audioClip
        StartCoroutine(DestroyAfterRandomSound(audioSource));
    }

    private IEnumerator DestroyAfterRandomSound(AudioSource audioSource)
    {
        yield return new WaitWhile(() => audioSource.isPlaying);

        Destroy(audioSource.gameObject);
    }
}
