using System.Collections.Generic;
using UnityEngine;

// Лабораторна робота № 9. Шаблони проєктування

// ---------- Singleton ----------
public class GameManager
{
    private static GameManager instance;

    // Єдина точка доступу: екземпляр створюється при першому зверненні
    public static GameManager Instance
    {
        get
        {
            if (instance == null) instance = new GameManager();
            return instance;
        }
    }

    private GameManager() { }   // приватний конструктор забороняє new ззовні

    public int score;
    public void AddScore(int value) => score += value;
}

// Два різні "скрипти" користуються одним GameManager
public class PlayerScore
{
    public void Collect(int points)
    {
        GameManager.Instance.AddScore(points);
        Debug.Log("PlayerScore: +" + points + " points");
    }
}

public class ScoreBoard
{
    public void Show()
    {
        Debug.Log("ScoreBoard shows score = " + GameManager.Instance.score);
    }
}

// ---------- Observer ----------
public interface ISubscriber
{
    // eventName передає, що саме сталося
    void UpdateUI(string eventName);
}

public class EventManager
{
    private List<ISubscriber> subscribers = new List<ISubscriber>();

    public void Subscribe(ISubscriber s)
    {
        subscribers.Add(s);
    }

    public void Unsubscribe(ISubscriber s)
    {
        subscribers.Remove(s);
    }

    // Розсилає повідомлення про подію всім підписникам
    public void Notify(string eventName)
    {
        foreach (ISubscriber s in subscribers)
        {
            s.UpdateUI(eventName);
        }
    }
}

public class HealthBarUI : ISubscriber
{
    public void UpdateUI(string eventName)
    {
        Debug.Log("UI: health bar reacts to \"" + eventName + "\"");
    }
}

public class ConsoleLogger : ISubscriber
{
    public void UpdateUI(string eventName)
    {
        Debug.Log("LOG: event \"" + eventName + "\"");
    }
}

// ---------- Порівняння: код без шаблону ----------
public class HudDirect
{
    public void Refresh() { Debug.Log("HUD refreshed"); }
}

public class LoggerDirect
{
    public void Write(string s) { Debug.Log("Logger: " + s); }
}

// Гравець напряму знає про кожну залежність: додати нову систему можна лише змінивши цей клас
public class PlayerDirect
{
    private HudDirect hud = new HudDirect();
    private LoggerDirect logger = new LoggerDirect();

    public void TakeDamage()
    {
        hud.Refresh();
        logger.Write("player took damage");
    }
}

// ---------- Поглиблене завдання: підбір предмета ----------
public class Player
{
    private EventManager events;

    public Player(EventManager e)
    {
        events = e;
    }

    public void PickUp(string item)
    {
        Debug.Log("Player picks up " + item);
        events.Notify("item picked: " + item);
    }
}

// ---------- Самостійна робота 1: Singleton для налаштувань ----------
public class MusicSettings
{
    private static MusicSettings instance;
    public static MusicSettings Instance
    {
        get
        {
            if (instance == null) instance = new MusicSettings();
            return instance;
        }
    }

    private MusicSettings() { }

    public int musicVolume = 50;

    public void SetVolume(int value)
    {
        musicVolume = Mathf.Clamp(value, 0, 100);
        Debug.Log("Music volume = " + musicVolume);
    }
}

// ---------- Самостійна робота 2: Observer для досягнень ----------
public class AchievementSystem : ISubscriber
{
    private int pickups = 0;

    public void UpdateUI(string eventName)
    {
        if (eventName.StartsWith("item picked"))
        {
            pickups++;
            Debug.Log("Achievement progress: items collected = " + pickups);
            if (pickups == 3) Debug.Log("Achievement unlocked: Collector!");
        }
    }
}

public class Lab9_Patterns : MonoBehaviour
{
    void Start()
    {
        // 3. Singleton: два об'єкти бачать один GameManager
        Debug.Log("--- Singleton: GameManager ---");
        PlayerScore ps = new PlayerScore();
        ScoreBoard sb = new ScoreBoard();
        ps.Collect(10);
        ps.Collect(5);
        sb.Show();
        Debug.Log("Same instance: " + ReferenceEquals(GameManager.Instance, GameManager.Instance));

        // 4. Observer
        Debug.Log("--- Observer: EventManager ---");
        EventManager events = new EventManager();
        HealthBarUI ui = new HealthBarUI();
        ConsoleLogger logger = new ConsoleLogger();
        events.Subscribe(ui);
        events.Subscribe(logger);
        events.Notify("player damaged");

        events.Unsubscribe(ui);
        Debug.Log("UI unsubscribed:");
        events.Notify("player healed");
        events.Subscribe(ui);

        // 5. Без шаблону
        Debug.Log("--- without a pattern ---");
        PlayerDirect direct = new PlayerDirect();
        direct.TakeDamage();

        // 6. Система сповіщень про підбір предмета + досягнення
        Debug.Log("--- item pickup notifications ---");
        AchievementSystem achievements = new AchievementSystem();
        events.Subscribe(achievements);
        Player hero = new Player(events);
        hero.PickUp("Sword");
        hero.PickUp("Shield");
        hero.PickUp("Potion");

        // Самостійна робота 1: Singleton для налаштувань звуку
        Debug.Log("--- self-work: MusicSettings singleton ---");
        MusicSettings.Instance.SetVolume(80);
        MusicSettings.Instance.SetVolume(150);
        Debug.Log("Volume read from another place = " + MusicSettings.Instance.musicVolume);
    }
}
