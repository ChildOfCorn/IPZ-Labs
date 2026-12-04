using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Лабораторна робота № 17. Патерн Adapter

// ---------- Target: інтерфейс, з яким працює гра ----------
public interface IInputController
{
    Vector3 GetMove();
}

// ---------- Adaptee: «старий» ввід з іншим інтерфейсом (імітація Input.GetKeyDown) ----------
public class OldInputSystem
{
    private List<string> pressed = new List<string>();

    public void Feed(string key) { pressed.Add(key); }   // клавіші надходять із подій IMGUI
    public void Clear() { pressed.Clear(); }

    public bool GetKeyDown(string key)
    {
        return pressed.Remove(key);   // клавіша «натиснута» один раз
    }
}

// ---------- Adapter: старий API через новий інтерфейс ----------
public class OldInputAdapter : IInputController
{
    private OldInputSystem old;

    public OldInputAdapter(OldInputSystem old) { this.old = old; }

    public Vector3 GetMove()
    {
        if (old.GetKeyDown("w")) return Vector3.forward;
        if (old.GetKeyDown("s")) return Vector3.back;
        if (old.GetKeyDown("a")) return Vector3.left;
        if (old.GetKeyDown("d")) return Vector3.right;
        return Vector3.zero;
    }
}

// ---------- Нове джерело вводу: екранні стрілки, одразу реалізує IInputController ----------
public class ScreenInput : IInputController
{
    private Vector3 pending = Vector3.zero;

    public void Press(Vector3 direction) { pending += direction; }
    public void Clear() { pending = Vector3.zero; }

    public Vector3 GetMove()
    {
        Vector3 v = pending;
        pending = Vector3.zero;
        return v;
    }
}

// ---------- Гравець працює лише з інтерфейсом ----------
public class PlayerMover : MonoBehaviour
{
    private IInputController input;

    public void SetInput(IInputController newInput)
    {
        input = newInput;
        Debug.Log("Input source: " + input.GetType().Name);
    }

    private void Update()
    {
        if (input == null) return;
        Vector3 move = input.GetMove();
        if (move.sqrMagnitude > 0f)
        {
            transform.position += move;
            Debug.Log("Player moved to (" + transform.position.x.ToString("0", CultureInfo.InvariantCulture) + ", " + transform.position.z.ToString("0", CultureInfo.InvariantCulture) + ")");
        }
    }
}

// ---------- Аудіо: Target і два адаптери ----------
public interface IAudioPlayer
{
    void PlaySound(string file);
}

// Несумісна «зовнішня бібліотека» з прикладу
public class LegacySoundSystem
{
    public void PlayWav(string file)
    {
        Debug.Log("Playing WAV file: " + file);
    }
}

public class AudioAdapter : IAudioPlayer
{
    private LegacySoundSystem legacySystem = new LegacySoundSystem();

    public void PlaySound(string file)
    {
        legacySystem.PlayWav(file);
    }
}

// Умовний API на кшталт FMOD: події за шляхом і з параметром гучності
public class FmodLikeSystem
{
    public void StartEvent(string eventPath, float volume)
    {
        Debug.Log("FMOD-like event started: " + eventPath + ", volume = " + volume.ToString("0.0", CultureInfo.InvariantCulture));
    }
}

public class FmodAdapter : IAudioPlayer
{
    private FmodLikeSystem fmod = new FmodLikeSystem();

    public void PlaySound(string file)
    {
        string name = System.IO.Path.GetFileNameWithoutExtension(file);
        fmod.StartEvent("event:/" + name, 1f);
    }
}

// Адаптер до справжнього AudioSource Unity (тихий тон замість файлу)
public class UnityAudioAdapter : IAudioPlayer
{
    private AudioSource source;

    public UnityAudioAdapter(AudioSource source) { this.source = source; }

    public void PlaySound(string file)
    {
        int rate = 44100;
        float[] data = new float[rate];
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = Mathf.Sin(2f * Mathf.PI * 330f * i / rate) * 0.3f;
        }
        AudioClip clip = AudioClip.Create(file, data.Length, 1, rate, false);
        clip.SetData(data, 0);
        source.clip = clip;
        source.volume = 0.05f;
        source.Play();
        Debug.Log("Unity AudioSource plays: " + file + ", isPlaying = " + source.isPlaying);
    }
}

// ---------- Демонстрація ----------
public class Lab17_Adapter : MonoBehaviour
{
    private OldInputSystem oldInput = new OldInputSystem();
    private ScreenInput screenInput = new ScreenInput();
    private PlayerMover mover;
    private bool useOld = true;

    private void UseOld()
    {
        useOld = true;
        oldInput.Clear();
        mover.SetInput(new OldInputAdapter(oldInput));
    }

    private void UseScreen()
    {
        useOld = false;
        screenInput.Clear();
        mover.SetInput(screenInput);
    }

    private IEnumerator Start()
    {
        GameObject pg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pg.name = "Player";
        pg.transform.position = new Vector3(0f, 0.5f, 0f);
        pg.GetComponent<Renderer>().material.color = new Color(0.2f, 0.5f, 0.95f);
        mover = pg.AddComponent<PlayerMover>();
        Camera.main.transform.position = new Vector3(0f, 9f, -6f);
        Camera.main.transform.rotation = Quaternion.Euler(60f, 0f, 0f);

        Debug.Log("--- old input through the adapter ---");
        UseOld();
        oldInput.Feed("w");
        yield return null;
        yield return null;
        oldInput.Feed("d");
        yield return null;
        yield return null;

        Debug.Log("--- source is changed, player code is the same ---");
        UseScreen();
        screenInput.Press(Vector3.back);
        yield return null;
        yield return null;
        screenInput.Press(Vector3.left);
        yield return null;
        yield return null;

        Debug.Log("--- audio adapters ---");
        IAudioPlayer[] players = new IAudioPlayer[]
        {
            new AudioAdapter(),
            new FmodAdapter(),
            new UnityAudioAdapter(gameObject.AddComponent<AudioSource>())
        };
        foreach (IAudioPlayer player in players)
        {
            player.PlaySound("battle_theme.wav");
        }
        Debug.Log("--- use the keys W A S D or the buttons ---");
    }

    private void OnGUI()
    {
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 24;
        GUI.skin.label.fontSize = 26;
        Event ev = Event.current;
        if (ev != null && ev.type == EventType.KeyDown && useOld)
        {
            string key = ev.keyCode.ToString().ToLower();
            if (key.Length == 1) oldInput.Feed(key);   // клавіші W A S D для старого джерела
        }
        if (mover == null) return;
        GUI.Label(new Rect(20, 8, 1000, 40), "Source: " + (useOld ? "OldInputAdapter (keys W A S D)" : "ScreenInput (arrows)"));
        if (GUI.Button(new Rect(20, 55, 300, 50), "Use old input")) UseOld();
        if (GUI.Button(new Rect(330, 55, 300, 50), "Use screen input")) UseScreen();
        if (GUI.Button(new Rect(20, 115, 70, 50), "W")) oldInput.Feed("w");
        if (GUI.Button(new Rect(100, 115, 70, 50), "A")) oldInput.Feed("a");
        if (GUI.Button(new Rect(180, 115, 70, 50), "S")) oldInput.Feed("s");
        if (GUI.Button(new Rect(260, 115, 70, 50), "D")) oldInput.Feed("d");
        if (GUI.Button(new Rect(340, 115, 70, 50), "Up")) screenInput.Press(Vector3.forward);
        if (GUI.Button(new Rect(420, 115, 70, 50), "Left")) screenInput.Press(Vector3.left);
        if (GUI.Button(new Rect(500, 115, 70, 50), "Down")) screenInput.Press(Vector3.back);
        if (GUI.Button(new Rect(580, 115, 70, 50), "Right")) screenInput.Press(Vector3.right);
    }
}
