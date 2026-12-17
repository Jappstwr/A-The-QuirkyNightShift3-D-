using UnityEngine;
using UnityEngine.Rendering;

public class SoundFXScript : MonoBehaviour
{
    public static SoundFXScript Instance;

    [SerializeField] private AudioSource soundEffectObject;

    public AudioSource computerSource;
    public AudioSource ambienceSource;
    public AudioSource flashlightSource;

    public AudioClip computerLoop;
    public AudioClip ambienceLoop;
    public AudioClip flashlightLoop;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        computerSource.clip = computerLoop;
        ambienceSource.clip = ambienceLoop;
        flashlightSource.clip = flashlightLoop;
    }
    public void StopAmbience()
    {
        ambienceSource.Stop();
    }

    public void StartAmbience()
    {
        ambienceSource.Play();
    }

    public void StartFlashlight()
    {
        flashlightSource.Play();
    }

    public void StopFlashlight()
    {
        flashlightSource.Stop();
    }

    public void StartComputer()
    {
        computerSource.Play();
    }

    public void StopBreathing()
    {
        computerSource.Stop();
    }
    public void PlaySoundEffect(AudioClip audioClip, float volume)
    {
        AudioSource audioSource = Instantiate(soundEffectObject);

        audioSource.clip = audioClip;

        audioSource.volume = volume;

        audioSource.Play();

        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
    }
}
