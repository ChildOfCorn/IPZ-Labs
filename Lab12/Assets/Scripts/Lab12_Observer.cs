using System;
using System.Collections.Generic;
using UnityEngine;

// Лабораторна робота № 12. Патерн Observer

// ---------- Класичний Observer ----------
public interface IObserver
{
    void UpdateData(int score);
}

public class ScoreManager
{
    private List<IObserver> observers = new List<IObserver>();
    private int score;

    public void AddObserver(IObserver observer) => observers.Add(observer);
    public void RemoveObserver(IObserver observer) => observers.Remove(observer);

    public void AddScore(int value)
    {
        score += value;
        NotifyObservers();   // видавець сповіщає всіх підписників
    }

    private void NotifyObservers()
    {
        foreach (var obs in observers)
            obs.UpdateData(score);
    }
}

public class ScoreUI : IObserver
{
    public void UpdateData(int score)
    {
        Debug.Log("Score updated: " + score);
    }
}

public class ScoreAchievements : IObserver
{
    public void UpdateData(int score)
    {
        Debug.Log("Achievements check: score " + score + (score >= 30 ? " - reached 30!" : ""));
    }
}

// ---------- Observer через події Unity ----------
public class PlayerHealth : MonoBehaviour
{
    public static event Action<int> OnHealthChanged;
    private int health = 100;
    public int Health { get { return health; } }

    public void TakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        OnHealthChanged?.Invoke(health);   // видавець нічого не знає про підписників
    }
}

public class HealthUI : MonoBehaviour
{
    private void OnEnable() => PlayerHealth.OnHealthChanged += UpdateHealth;
    private void OnDisable() => PlayerHealth.OnHealthChanged -= UpdateHealth;   // відписка

    private void UpdateHealth(int value)
    {
        Debug.Log("HealthUI: Player health: " + value);
    }
}

// Другий спостерігач: реагує на зменшення HP звуком (у лабораторній виводить повідомлення)
public class AudioManager : MonoBehaviour
{
    private void OnEnable() => PlayerHealth.OnHealthChanged += PlayHitSound;
    private void OnDisable() => PlayerHealth.OnHealthChanged -= PlayHitSound;

    private void PlayHitSound(int hp)
    {
        Debug.Log("AudioManager: hit sound played (HP left " + hp + ")");
    }
}

// ---------- Порівняння: прямі виклики та події (без Debug.Log усередині) ----------
public class CounterA { public int count; public void Hit(int v) { count += v; } }
public class CounterB { public int count; public void Hit(int v) { count += v; } }

public class DirectPlayer
{
    private CounterA a = new CounterA();
    private CounterB b = new CounterB();
    public void TakeDamage(int v) { a.Hit(v); b.Hit(v); }   // видавець знає кожного отримувача
    public int Total { get { return a.count + b.count; } }
}

public class EventPlayer
{
    public event Action<int> OnDamage;
    public void TakeDamage(int v) { OnDamage?.Invoke(v); }   // видавець знає лише про подію
}

// ---------- Самостійна робота: подія OnItemCollected ----------
public static class GameEvents
{
    public static event Action<string> OnItemCollected;

    public static void ItemCollected(string item)
    {
        OnItemCollected?.Invoke(item);
    }
}

public class InventoryUI
{
    private int total;
    public InventoryUI() { GameEvents.OnItemCollected += OnItem; }
    public void Dispose() { GameEvents.OnItemCollected -= OnItem; }
    private void OnItem(string item)
    {
        total++;
        Debug.Log("InventoryUI: " + item + " added, items in bag = " + total);
    }
}

public class SoundPlayer
{
    public SoundPlayer() { GameEvents.OnItemCollected += OnItem; }
    public void Dispose() { GameEvents.OnItemCollected -= OnItem; }
    private void OnItem(string item)
    {
        Debug.Log("SoundPlayer: pickup sound for " + item);
    }
}

public class StatsTracker
{
    private Dictionary<string, int> counts = new Dictionary<string, int>();
    public StatsTracker() { GameEvents.OnItemCollected += OnItem; }
    public void Dispose() { GameEvents.OnItemCollected -= OnItem; }
    private void OnItem(string item)
    {
        if (!counts.ContainsKey(item)) counts[item] = 0;
        counts[item]++;
    }
    public string Summary()
    {
        List<string> keys = new List<string>(counts.Keys);
        keys.Sort();
        List<string> parts = new List<string>();
        foreach (string key in keys) parts.Add(key + " x" + counts[key]);
        return string.Join(", ", parts);
    }
}

// Лог усіх подій у консолі
public class EventLog
{
    private List<string> entries = new List<string>();
    public int Count { get { return entries.Count; } }

    public EventLog()
    {
        GameEvents.OnItemCollected += OnItem;
        PlayerHealth.OnHealthChanged += OnHealth;
    }

    public void Dispose()
    {
        GameEvents.OnItemCollected -= OnItem;
        PlayerHealth.OnHealthChanged -= OnHealth;
    }

    private void OnItem(string item) { Write("OnItemCollected(" + item + ")"); }
    private void OnHealth(int hp) { Write("OnHealthChanged(" + hp + ")"); }

    private void Write(string text)
    {
        entries.Add(text);
        Debug.Log("[EventLog] #" + entries.Count + " " + text);
    }
}

// ---------- Демонстрація ----------
public class Lab12_Observer : MonoBehaviour
{
    private PlayerHealth player;

    private void Start()
    {
        // 1. Класичний Observer
        Debug.Log("--- classic Observer: ScoreManager ---");
        ScoreManager manager = new ScoreManager();
        ScoreUI ui = new ScoreUI();
        manager.AddObserver(ui);
        manager.AddObserver(new ScoreAchievements());
        manager.AddScore(10);
        manager.AddScore(20);
        manager.RemoveObserver(ui);
        Debug.Log("ScoreUI unsubscribed:");
        manager.AddScore(5);

        // 2. Події Unity: Player, HealthUI, AudioManager
        Debug.Log("--- Unity events: OnHealthChanged ---");
        player = new GameObject("Player").AddComponent<PlayerHealth>();
        HealthUI healthUI = new GameObject("HealthUI").AddComponent<HealthUI>();
        new GameObject("AudioManager").AddComponent<AudioManager>();
        player.TakeDamage(10);
        player.TakeDamage(15);
        healthUI.enabled = false;   // OnDisable відписує HealthUI
        Debug.Log("HealthUI disabled (unsubscribed):");
        player.TakeDamage(5);
        healthUI.enabled = true;

        // 3. Прямі виклики та події
        Debug.Log("--- direct calls vs events (1 000 000 calls) ---");
        DirectPlayer direct = new DirectPlayer();
        EventPlayer viaEvent = new EventPlayer();
        CounterA ca = new CounterA();
        CounterB cb = new CounterB();
        viaEvent.OnDamage += ca.Hit;
        viaEvent.OnDamage += cb.Hit;
        int n = 1000000;
        System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < n; i++) direct.TakeDamage(1);
        sw.Stop();
        long directMs = sw.ElapsedMilliseconds;
        sw.Restart();
        for (int i = 0; i < n; i++) viaEvent.TakeDamage(1);
        sw.Stop();
        long eventMs = sw.ElapsedMilliseconds;
        Debug.Log("Direct calls: " + directMs + " ms, total = " + direct.Total);
        Debug.Log("Event calls: " + eventMs + " ms, total = " + (ca.count + cb.count));

        // 4. Самостійна робота: OnItemCollected
        Debug.Log("--- OnItemCollected: several subscribers ---");
        EventLog log = new EventLog();
        InventoryUI inventory = new InventoryUI();
        SoundPlayer sound = new SoundPlayer();
        StatsTracker stats = new StatsTracker();
        GameEvents.ItemCollected("Sword");
        GameEvents.ItemCollected("Potion");
        GameEvents.ItemCollected("Coin");
        GameEvents.ItemCollected("Coin");
        player.TakeDamage(20);
        Debug.Log("StatsTracker: " + stats.Summary());
        Debug.Log("Event log entries: " + log.Count);

        // Відписка: після Dispose подія OnItemCollected більше не доходить до цих об'єктів
        log.Dispose();
        inventory.Dispose();
        sound.Dispose();
        stats.Dispose();
        GameEvents.ItemCollected("Shield");
        Debug.Log("After Dispose: no subscriber reacted to Shield");
    }

    // Кнопки на екрані (IMGUI)
    private void OnGUI()
    {
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 26;
        GUI.skin.label.fontSize = 32;
        if (player == null) return;
        GUI.Label(new Rect(30, 15, 600, 50), "Player health: " + player.Health);
        if (GUI.Button(new Rect(30, 75, 260, 65), "Take damage (10)")) player.TakeDamage(10);
        if (GUI.Button(new Rect(310, 75, 260, 65), "Collect Sword")) GameEvents.ItemCollected("Sword");
        if (GUI.Button(new Rect(590, 75, 260, 65), "Collect Coin")) GameEvents.ItemCollected("Coin");
    }
}
