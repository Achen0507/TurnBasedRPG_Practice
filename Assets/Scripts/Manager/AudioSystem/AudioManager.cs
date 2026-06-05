using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("音效配置")]
    public AudioSource musicSource;
    public AudioSource sfxSource;


    public AudioClip battleMusic;
    public AudioClip townMusic;
    public AudioClip mazeMusic;

    [Header("音量")]
    [Range(0, 1)] public float sfxVolume = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 根据场景名播放不同音乐
        if (scene.name == "Battle01Scene")
        {
            PlayMusic(battleMusic);
        }
        else if (scene.name == "SampleScene" || scene.name == "Room01Scene" || scene.name == "Room02Scene")
        {
            PlayMusic(townMusic);
        }
        else if (scene.name == "Migong01Scene"|| scene.name == "Migong01Scene_pro")
        {
            PlayMusic(mazeMusic);
        }
    }
    public void PlayMusic(AudioClip clip)
    {
        if (musicSource.clip == clip) return;
        musicSource.clip = clip;
        musicSource.Play();
    }
    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}
