using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource seSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 基本再生（音量指定あり）
    public void PlaySE(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        seSource.PlayOneShot(clip, volume);
    }
}