using UnityEngine;
using Unity.Scripting.LifecycleManagement;

public partial class AudioManager : MonoBehaviour
{
    [AutoStaticsCleanup]
    public static AudioManager Instance { get; private set; }
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip clickClip;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ApplySettings();

        if (musicSource != null && musicClip != null)
        {
            musicSource.clip = musicClip;
            musicSource.Play();
        }
    }

    public void ApplySettings()
    {
        if (musicSource != null)
            musicSource.mute =
                PlayerPrefs.GetInt("Settings.Music", 1) == 0;

        if (sfxSource != null)
            sfxSource.mute =
                PlayerPrefs.GetInt("Settings.Sound", 1) == 0;
    }

    public void PlayClick()
    {
        if (sfxSource != null && clickClip != null
            && !sfxSource.mute)
        {
            sfxSource.PlayOneShot(clickClip);
        }
    }
    private AudioSource soundOffSource;

    public void PlaySoundOffClick()
    {
        if (sfxSource == null || clickClip == null)
            return;

        if (soundOffSource == null)
        {
            soundOffSource = gameObject.AddComponent<AudioSource>();
            soundOffSource.playOnAwake = false;
            soundOffSource.spatialBlend = 0f;
        }

        soundOffSource.volume = sfxSource.volume;
        soundOffSource.PlayOneShot(clickClip);
    }
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}