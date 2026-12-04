using System;
using System.Collections.Generic;
using UnityEngine;

// Лабораторна робота № 11. Патерн Factory Method

// ---------- Продукти ----------
public interface IEnemy
{
    void Attack();
}

public class Goblin : IEnemy
{
    public void Attack() => Debug.Log("Goblin attacks!");
}

public class Troll : IEnemy
{
    public void Attack() => Debug.Log("Troll smashes!");
}

// ---------- Класична фабрика: код ззовні не викликає new Goblin() ----------
public class EnemyFactory
{
    public static IEnemy CreateEnemy(string type)
    {
        switch (type)
        {
            case "Goblin": return new Goblin();
            case "Troll": return new Troll();
            default: throw new ArgumentException("Unknown type: " + type);
        }
    }
}

// ---------- Фабрика для Unity: тип ворога задається конфігом ScriptableObject ----------
public class EnemyConfig : ScriptableObject
{
    public string enemyName;
    public PrimitiveType shape;
    public Color color;
    public float scale = 1f;
    public string attackMessage;
}

// Компонент, який отримує створений об'єкт; поведінка береться з конфіга
public class ConfiguredEnemy : MonoBehaviour, IEnemy
{
    public string message;

    public void Attack()
    {
        Debug.Log(message);
    }
}

public class EnemySpawner : MonoBehaviour
{
    private Dictionary<string, EnemyConfig> configs = new Dictionary<string, EnemyConfig>();
    private int spawned = 0;
    public int SpawnedCount { get { return spawned; } }

    // Новий тип ворога додається реєстрацією конфіга, код фабрики не змінюється
    public void Register(EnemyConfig config)
    {
        configs[config.enemyName] = config;
        Debug.Log("Registered enemy type: " + config.enemyName);
    }

    // Фабричний метод
    public GameObject CreateEnemy(string type)
    {
        EnemyConfig cfg;
        if (!configs.TryGetValue(type, out cfg))
        {
            Debug.Log("Unknown enemy type: " + type);
            return null;
        }
        spawned++;
        GameObject go = GameObject.CreatePrimitive(cfg.shape);
        go.name = cfg.enemyName + " #" + spawned;
        go.transform.localScale = Vector3.one * cfg.scale;
        go.transform.position = new Vector3(-5f + spawned * 1.8f, cfg.scale * 0.5f, 0f);
        go.GetComponent<Renderer>().material.color = cfg.color;
        go.AddComponent<ConfiguredEnemy>().message = cfg.attackMessage;
        Debug.Log("Spawned " + go.name);
        return go;
    }
}

// ---------- Самостійна робота: WeaponFactory ----------
public interface IWeapon
{
    string Name { get; }
    int Range { get; }
    void Attack();
}

public class Sword : IWeapon
{
    public string Name { get { return "Sword"; } }
    public int Range { get { return 2; } }
    public void Attack() => Debug.Log("Sword: swing! Damage 25, range 2");
}

public class Bow : IWeapon
{
    public string Name { get { return "Bow"; } }
    public int Range { get { return 20; } }
    public void Attack() => Debug.Log("Bow: arrow flies! Damage 15, range 20");
}

public class MagicOrb : IWeapon
{
    public string Name { get { return "Magic orb"; } }
    public int Range { get { return 10; } }
    public void Attack() => Debug.Log("Magic orb: fireball! Damage 30 + burning effect, range 10");
}

public class WeaponFactory
{
    public static IWeapon Create(string type)
    {
        switch (type)
        {
            case "Sword": return new Sword();
            case "Bow": return new Bow();
            case "Magic": return new MagicOrb();
            default: throw new ArgumentException("Unknown weapon: " + type);
        }
    }
}

// ---------- Демонстрація ----------
public class Lab11_Factory : MonoBehaviour
{
    private EnemySpawner spawner;
    private IWeapon weapon;

    private static EnemyConfig MakeConfig(string name, PrimitiveType shape, Color color, float scale, string message)
    {
        EnemyConfig c = ScriptableObject.CreateInstance<EnemyConfig>();
        c.enemyName = name;
        c.shape = shape;
        c.color = color;
        c.scale = scale;
        c.attackMessage = message;
        return c;
    }

    private void Start()
    {
        // 1. Класична фабрика
        Debug.Log("--- EnemyFactory (classic) ---");
        IEnemy troll = EnemyFactory.CreateEnemy("Troll");
        troll.Attack();
        EnemyFactory.CreateEnemy("Goblin").Attack();
        try
        {
            EnemyFactory.CreateEnemy("Dragon");
        }
        catch (ArgumentException e)
        {
            Debug.Log("Factory error: " + e.Message);
        }

        // 2. Spawner: ворогів створює фабричний метод CreateEnemy(type)
        Debug.Log("--- EnemySpawner: CreateEnemy(type) ---");
        spawner = gameObject.AddComponent<EnemySpawner>();
        spawner.Register(MakeConfig("Goblin", PrimitiveType.Sphere, new Color(0.2f, 0.8f, 0.2f), 0.8f, "Goblin attacks!"));
        spawner.Register(MakeConfig("Troll", PrimitiveType.Cube, new Color(0.5f, 0.35f, 0.2f), 1.6f, "Troll smashes!"));
        GameObject g1 = spawner.CreateEnemy("Goblin");
        GameObject t1 = spawner.CreateEnemy("Troll");
        spawner.CreateEnemy("Dragon");
        g1.GetComponent<IEnemy>().Attack();
        t1.GetComponent<IEnemy>().Attack();

        // 3. Новий ворог без зміни коду фабрики
        Debug.Log("--- new enemy type without editing the factory ---");
        spawner.Register(MakeConfig("Orc", PrimitiveType.Cube, new Color(0.8f, 0.2f, 0.2f), 1.2f, "Orc swings an axe!"));
        GameObject o1 = spawner.CreateEnemy("Orc");
        o1.GetComponent<IEnemy>().Attack();

        // 4. Самостійна робота: WeaponFactory
        Debug.Log("--- WeaponFactory ---");
        foreach (string type in new string[] { "Sword", "Bow", "Magic" })
        {
            IWeapon w = WeaponFactory.Create(type);
            Debug.Log("Created weapon: " + w.Name + " (range " + w.Range + ")");
            w.Attack();
        }
        weapon = WeaponFactory.Create("Sword");
    }

    // Кнопки на екрані (IMGUI): спавн ворогів і вибір зброї
    private void OnGUI()
    {
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 26;
        GUI.skin.label.fontSize = 30;
        if (spawner == null) return;
        GUI.Label(new Rect(30, 15, 700, 45), "Enemies: " + spawner.SpawnedCount + "   Weapon: " + weapon.Name);
        if (GUI.Button(new Rect(30, 70, 230, 60), "Spawn Goblin")) spawner.CreateEnemy("Goblin");
        if (GUI.Button(new Rect(280, 70, 230, 60), "Spawn Troll")) spawner.CreateEnemy("Troll");
        if (GUI.Button(new Rect(530, 70, 230, 60), "Spawn Orc")) spawner.CreateEnemy("Orc");
        if (GUI.Button(new Rect(30, 145, 230, 60), "Sword")) weapon = WeaponFactory.Create("Sword");
        if (GUI.Button(new Rect(280, 145, 230, 60), "Bow")) weapon = WeaponFactory.Create("Bow");
        if (GUI.Button(new Rect(530, 145, 230, 60), "Magic orb")) weapon = WeaponFactory.Create("Magic");
        if (GUI.Button(new Rect(30, 220, 480, 60), "Attack with weapon")) weapon.Attack();
    }
}
