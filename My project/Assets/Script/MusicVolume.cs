using UnityEngine;

public class MusicVolume : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [Range(0f, 1f)][SerializeField] private float volume = 0.8f;

    void Start()
    {
        musicSource.volume = volume;
    }

    public void SetVolume(float v)
    {
        musicSource.volume = Mathf.Clamp01(v);
    }
}