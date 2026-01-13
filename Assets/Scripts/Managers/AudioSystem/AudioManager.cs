using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer")]
    [SerializeField] private AudioMixer masterMixer;

    [Header("Music Playlist")]
    [SerializeField] private List<AudioClip> musicPlaylist;

    [Header("Sounds")]
    [SerializeField] private List<Sound> sounds;

    [Header("SFX Pool")]
    [SerializeField] private int sfxPoolSize = 10;
    private List<AudioSource> sfxPool = new();
    private int sfxPoolIndex = 0;

    private AudioSource musicSource;
    private int currentTrack = 0;

    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;

        [Header("Pitch")]
        [Range(0.1f, 3f)] public float minPitch = 1f;
        [Range(0.1f, 3f)] public float maxPitch = 1f;

        [Header("Spatial")]
        public bool is2D = false;
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSavedVolumes();
        InitializeMusicSource();
        InitializeSFXPool();
    }
    private void Update()
    {
        // Check if music finished
        if (!musicSource.isPlaying && musicPlaylist.Count > 0)
        {
            PlayMusicPlaylist(currentTrack);
            currentTrack = (currentTrack + 1) % musicPlaylist.Count;
        }
    }

    private void Start()
    {
        StartMusicPlaylist();
    }

    private void StartMusicPlaylist()
    {
        if (musicPlaylist.Count > 0)
        {
            PlayMusicPlaylist(currentTrack);
            currentTrack = (currentTrack + 1) % musicPlaylist.Count;
        }
    }

    private void InitializeMusicSource()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.outputAudioMixerGroup = masterMixer.FindMatchingGroups("Music")[0];
        musicSource.loop = false;
    }

    public void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat("MasterVolume", value);
        float v = Mathf.Clamp(value, 0.0001f, 1f);
        masterMixer.SetFloat("MasterVolume", Mathf.Log10(v) * 20);
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat("MusicVolume", value);
        float v = Mathf.Clamp(value, 0.0001f, 1f);
        masterMixer.SetFloat("MusicVolume", Mathf.Log10(v) * 20);
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat("SFX_Volume", value);
        float v = Mathf.Clamp(value, 0.0001f, 1f);
        masterMixer.SetFloat("SFX_Volume", Mathf.Log10(v) * 20);
    }

    public void PlayMusicPlaylist(int index)
    {
        if (index < 0 || index >= musicPlaylist.Count) return;
        musicSource.clip = musicPlaylist[index];
        musicSource.Play();
    }

    private void InitializeSFXPool()
    {
        AudioMixerGroup sfxGroup = masterMixer.FindMatchingGroups("SFX")[0];

        for (int i = 0; i < sfxPoolSize; i++)
        {
            AudioSource src = new GameObject("SFX_Source_" + i).AddComponent<AudioSource>();
            src.transform.SetParent(transform);
            src.outputAudioMixerGroup = sfxGroup;
            src.spatialBlend = 1f; // 3D
            src.playOnAwake = false;

            sfxPool.Add(src);
        }
    }

    public void PlaySound(string soundName, Vector3 pos)
    {
        Debug.Log("zvuk");
        Sound s = sounds.Find(x => x.name == soundName);
        if (s == null)
        {
            Debug.LogWarning("Sound not found: " + soundName);
            return;
        }

        AudioSource src = sfxPool[sfxPoolIndex];
        sfxPoolIndex = (sfxPoolIndex + 1) % sfxPool.Count;

        src.clip = s.clip;
        src.volume = s.volume;
        src.pitch = Random.Range(s.minPitch, s.maxPitch);

        if (s.is2D)
        {
            src.spatialBlend = 0f;  
            src.transform.localPosition = Vector3.zero;
        }
        else
        {
            src.spatialBlend = 1f;
            src.transform.position = pos;
        }

        src.Stop();
        src.Play();
    }


    //AudioManager.Instance.PlaySound("Gunshot", transform.position);


    public float GetMasterVolume()
    {
        masterMixer.GetFloat("MasterVolume", out float value);
        return Mathf.Pow(10f, value / 20f);
    }

    public float GetMusicVolume()
    {
        masterMixer.GetFloat("MusicVolume", out float value);
        return Mathf.Pow(10f, value / 20f);
    }

    public float GetSFXVolume()
    {
        masterMixer.GetFloat("SFX_Volume", out float value);
        return Mathf.Pow(10f, value / 20f);
    }

    private void LoadSavedVolumes()
    {
        float master = Mathf.Clamp01(PlayerPrefs.GetFloat("MasterVolume", 1f));
        float music = Mathf.Clamp01(PlayerPrefs.GetFloat("MusicVolume", 1f));
        float sfx = Mathf.Clamp01(PlayerPrefs.GetFloat("SFX_Volume", 1f));


        // Apply to mixer immediately
        SetMasterVolume(master);
        SetMusicVolume(music);
        SetSFXVolume(sfx);
    }

}
