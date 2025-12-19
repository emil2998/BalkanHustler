using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
    }

    [Header("Mixer")]
    public AudioMixer masterMixer;

    [Header("Sounds")]
    public List<Sound> sounds;

    [Header("Music Playlist")]
    public List<AudioClip> musicPlaylist;

    private AudioSource musicSource;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Music Source
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.outputAudioMixerGroup = masterMixer.FindMatchingGroups("Music")[0];
        musicSource.loop = false;
    }


    // Control master volume from slider
    public void SetMasterVolume(float value)
    {
        float v = Mathf.Clamp(value, 0.0001f, 1f);
        masterMixer.SetFloat("MasterVolume", Mathf.Log10(v) * 20);
    }

    // Control music volume from slider
    public void SetMusicVolume(float value)
    {
        float v = Mathf.Clamp(value, 0.0001f, 1f);
        masterMixer.SetFloat("MusicVolume", Mathf.Log10(v) * 20);
    }
    // Play music track
    public void PlayMusic(int index)
    {
        if (index < 0 || index >= musicPlaylist.Count) return;
        musicSource.clip = musicPlaylist[index];
        musicSource.Play();
    }

    // Play one-shot SFX
    public void Play(string soundName, Vector3 pos)
    {
        Sound s = sounds.Find(x => x.name == soundName);
        if (s != null)
        {
            AudioSource src = new GameObject("SFX_" + soundName).AddComponent<AudioSource>();
            src.outputAudioMixerGroup = masterMixer.FindMatchingGroups("SFX")[0];
            src.clip = s.clip;
            src.transform.position = pos;
            src.spatialBlend = 1f; // 3D positional
            src.Play();
            Destroy(src.gameObject, s.clip.length);
        }
    }

    private int currentTrack = 0;
    private void Update()
    {
        if (!musicSource.isPlaying && musicPlaylist.Count > 0)
        {
            PlayMusic(currentTrack);
            currentTrack = (currentTrack + 1) % musicPlaylist.Count;
        }
    }



    //  Play positional sound in world (explosions, footsteps, etc.)
    public void PlayAtPosition(string soundName, Vector3 position)
    {
        Sound s = sounds.Find(x => x.name == soundName);
        if (s != null) AudioSource.PlayClipAtPoint(s.clip, position);
        else Debug.LogWarning("Sound not found: " + soundName);
    }

    //AudioManager.Instance.Play("Gunshot");
    //AudioManager.Instance.PlayAtPosition("Explosion", transform.position);
}
