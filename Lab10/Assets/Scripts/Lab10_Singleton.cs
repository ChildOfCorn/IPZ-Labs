using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

// Лабораторна робота № 10. Патерн Singleton

// ---------- GameManager: єдиний об'єкт зі спільним станом гри ----------
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public int Score { get; private set; }

    private void Awake()
    {
        // Якщо екземпляр уже є, новий об'єкт знищується
        if (Instance != null && Instance != this)
        {
            Debug.Log("Duplicate GameManager destroyed");
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);   // не знищувати при переході між сценами
        Debug.Log("GameManager created");
    }

    public void AddScore(int value)
    {
        Score += value;
        Debug.Log("Score = " + Score);
    }
}

// ---------- AudioManager: та сама логіка Singleton + фонова музика ----------
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    private AudioSource source;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("Duplicate AudioManager destroyed");
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        source = gameObject.AddComponent<AudioSource>();
        Debug.Log("AudioManager created");
    }

    // Створює короткий тон і програє його по колу (тихо), без аудіофайлів
    public void PlayMusic()
    {
        int rate = 44100;
        float[] data = new float[rate * 2];
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = Mathf.Sin(2f * Mathf.PI * 220f * i / rate) * 0.3f;
        }
        AudioClip clip = AudioClip.Create("BackgroundTone", data.Length, 1, rate, false);
        clip.SetData(data, 0);
        source.clip = clip;
        source.loop = true;
        source.volume = 0.05f;
        source.Play();
        Debug.Log("AudioManager: background music started, loop = " + source.loop);
    }

    public bool IsPlaying
    {
        get { return source != null && source.isPlaying; }
    }
}

// ---------- Самостійна робота: SettingsManager із PlayerPrefs ----------
public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }
    public float soundVolume = 0.5f;
    public int graphicsQuality = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("Duplicate SettingsManager destroyed");
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("SettingsManager created");
    }

    public void Save()
    {
        PlayerPrefs.SetFloat("Lab10_Volume", soundVolume);
        PlayerPrefs.SetInt("Lab10_Quality", graphicsQuality);
        PlayerPrefs.Save();
        Debug.Log("Settings saved: volume = " + soundVolume.ToString("0.0", CultureInfo.InvariantCulture) + ", quality = " + graphicsQuality);
    }

    public void Load()
    {
        soundVolume = PlayerPrefs.GetFloat("Lab10_Volume", 0.5f);
        graphicsQuality = PlayerPrefs.GetInt("Lab10_Quality", 1);
        Debug.Log("Settings loaded: volume = " + soundVolume.ToString("0.0", CultureInfo.InvariantCulture) + ", quality = " + graphicsQuality);
    }
}

// ---------- Демонстрація ----------
public class Lab10_Singleton : MonoBehaviour
{
    private static bool reloaded = false;   // чи вже перезавантажували сцену

    private IEnumerator Start()
    {
        if (!reloaded)
        {
            Debug.Log("--- Singleton objects are created ---");
            new GameObject("GameManager").AddComponent<GameManager>();
            new GameObject("AudioManager").AddComponent<AudioManager>();
            new GameObject("SettingsManager").AddComponent<SettingsManager>();

            Debug.Log("--- GameManager.Instance ---");
            GameManager.Instance.AddScore(10);
            GameManager.Instance.AddScore(5);

            Debug.Log("--- attempt to create a duplicate ---");
            new GameObject("GameManager (copy)").AddComponent<GameManager>();
            yield return null;   // Destroy виконується в кінці кадру
            Debug.Log("GameManager objects in scene: " + FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length);

            Debug.Log("--- AudioManager ---");
            AudioManager.Instance.PlayMusic();

            Debug.Log("--- SettingsManager: PlayerPrefs ---");
            SettingsManager.Instance.soundVolume = 0.8f;
            SettingsManager.Instance.graphicsQuality = 2;
            SettingsManager.Instance.Save();
            SettingsManager.Instance.soundVolume = 0.1f;
            SettingsManager.Instance.graphicsQuality = 0;
            SettingsManager.Instance.Load();

            Debug.Log("--- reloading the scene ---");
            reloaded = true;
            yield return null;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            Debug.Log("--- after scene reload ---");
            Debug.Log("GameManager objects in scene: " + FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length);
            Debug.Log("Score is kept: " + GameManager.Instance.Score);
            Debug.Log("Music still playing: " + AudioManager.Instance.IsPlaying);
        }
    }

    // Кнопки на екрані (IMGUI): змінюють і показують Score через GameManager.Instance
    private void OnGUI()
    {
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 28;
        GUI.skin.label.fontSize = 32;
        if (GameManager.Instance == null) return;
        GUI.Label(new Rect(30, 20, 500, 50), "Score: " + GameManager.Instance.Score);
        if (GUI.Button(new Rect(30, 80, 260, 70), "+10 Score"))
        {
            GameManager.Instance.AddScore(10);
        }
        if (GUI.Button(new Rect(30, 170, 260, 70), "Save settings"))
        {
            SettingsManager.Instance.Save();
        }
    }
}
