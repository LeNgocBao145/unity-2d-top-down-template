using UnityEngine;
using UnityEngine.UI;

public class SoundEffectManager : MonoBehaviour
{
    private static SoundEffectManager Instance;
    private static AudioSource audioSource;
    private static AudioSource randomPitchAudioSource;
    private static AudioSource voiceAudioSource;
    private static SoundEffectLibrary soundEffectLibrary;
    [SerializeField] public Slider sfxSlider;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            AudioSource[] audioSources = GetComponents<AudioSource>();
            audioSource = audioSources[0];
            randomPitchAudioSource = audioSources[1];
            voiceAudioSource = audioSources[2];
            soundEffectLibrary = GetComponent<SoundEffectLibrary>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void Play(string soundName, bool randomPitch = false)
    {
        AudioClip audioClip = soundEffectLibrary.GetRandomClip(soundName);
        if (audioClip != null)
        {
            if (randomPitch)
            {
                randomPitchAudioSource.pitch = Random.Range(0.8f, 1.2f);
                randomPitchAudioSource.PlayOneShot(audioClip);
            }
            else
            {                
                audioSource.PlayOneShot(audioClip);
            }
        }        
    }

    public static void PlayVoice(AudioClip audioClip, float pitch = 1.0f)
    {
        if (audioClip != null)
        {
            voiceAudioSource.pitch = pitch;
            voiceAudioSource.PlayOneShot(audioClip);
        }
    }

    private void Start()
    {
        sfxSlider.onValueChanged.AddListener(val => OnVolumeChanged());
    }

    public void SetVolume(float volume)
    {
        audioSource.volume = volume;
        randomPitchAudioSource.volume = volume;
        voiceAudioSource.volume = volume;
    }

    public void OnVolumeChanged()
    {
        SetVolume(sfxSlider.value);
    }
}
