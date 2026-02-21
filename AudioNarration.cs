using UnityEngine;

public class AudioNarration : MonoBehaviour
{
    public AudioSource audioSource;

    public void PlayNarration()
    {
        if (!audioSource.isPlaying)
            audioSource.Play();
    }

    public void StopNarration()
    {
        if (audioSource.isPlaying)
            audioSource.Stop();
    }
}