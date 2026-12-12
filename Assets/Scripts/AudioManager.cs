using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip menuAmbient;   // фоновый шум меню
    [SerializeField] private AudioClip levelMusic;    // музыка уровней
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;

    private AudioSource music;
    private AudioSource sfx;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);   // дубликат из другой сцены
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.playOnAwake = false;
        music.volume = musicVolume;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;

        AudioListener.volume = SaveSystem.Volume;

        SceneManager.sceneLoaded += OnSceneLoaded;
        PlayForScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayForScene(scene.name);
    }

    private void PlayForScene(string sceneName)
    {
        AudioClip target = sceneName == "MainMenu" ? menuAmbient : levelMusic;

        if (target == null)
        {
            music.Stop();
            music.clip = null;
            return;
        }

        if (music.clip == target && music.isPlaying) return;   // не перезапускать

        music.clip = target;
        music.Play();
    }

    public void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        sfx.PlayOneShot(clip, sfxVolume * volume);
    }
}