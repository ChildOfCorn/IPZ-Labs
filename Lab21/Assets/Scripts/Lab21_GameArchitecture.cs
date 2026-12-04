using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Лабораторна робота № 21. Комбінація патернів:
// Singleton + Observer (GameManager), Factory (EnemyFactory), State (Enemy),
// Command (CommandInvoker) та Facade (GameFacade)

// ---------- Singleton + Observer: GameManager ----------
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action OnGameStarted;
    public event Action<int> OnScoreChanged;
    public event Action<int> OnPlayerHealthChanged;
    public event Action<string> OnEnemySpawned;

    public int Score { get; private set; }
    public int PlayerHealth { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartGame()
    {
        Score = 0;
        PlayerHealth = 100;
        Debug.Log("Game started!");
        if (OnGameStarted != null) OnGameStarted();
        if (OnScoreChanged != null) OnScoreChanged(Score);
        if (OnPlayerHealthChanged != null) OnPlayerHealthChanged(PlayerHealth);
    }

    public void AddScore(int value)
    {
        Score += value;
        if (OnScoreChanged != null) OnScoreChanged(Score);
    }

    public void DamagePlayer(int amount)
    {
        PlayerHealth = Mathf.Max(0, PlayerHealth - amount);
        if (PlayerHealth == 0) Debug.Log("Player defeated");
        if (OnPlayerHealthChanged != null) OnPlayerHealthChanged(PlayerHealth);
    }

    public void ReportSpawn(string enemyName)
    {
        if (OnEnemySpawned != null) OnEnemySpawned(enemyName);
    }
}

// ---------- Observer: UIManager підписується на події ----------
public class UIManager : MonoBehaviour
{
    private string message = "Press Start";
    private int score;
    private int hp = 100;
    private int spawned;

    private void OnEnable()
    {
        GameManager gm = GameManager.Instance;
        gm.OnGameStarted += ShowStartMessage;
        gm.OnScoreChanged += ShowScore;
        gm.OnPlayerHealthChanged += ShowHealth;
        gm.OnEnemySpawned += ShowSpawn;
    }

    private void OnDisable()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;
        gm.OnGameStarted -= ShowStartMessage;
        gm.OnScoreChanged -= ShowScore;
        gm.OnPlayerHealthChanged -= ShowHealth;
        gm.OnEnemySpawned -= ShowSpawn;
    }

    private void ShowStartMessage() { message = "Game started"; Debug.Log("UI: Game Started!"); }
    private void ShowScore(int s) { score = s; Debug.Log("UI: Score = " + s); }
    private void ShowHealth(int h) { hp = h; Debug.Log("UI: Player HP = " + h); }
    private void ShowSpawn(string n) { spawned++; message = n + " spawned"; Debug.Log("UI: " + n + " spawned"); }

    private void OnGUI()
    {
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.label.fontSize = 28;
        GUI.Label(new Rect(20, 8, 1240, 40), "Score: " + score + "    Player HP: " + hp + "    Enemies spawned: " + spawned);
        GUI.Label(new Rect(20, 48, 1240, 40), message);
    }
}

// ---------- State: стани ворога ----------
public interface IEnemyState
{
    string Name { get; }
    void Enter();
    void Update();
    void Exit();
}

public class Enemy : MonoBehaviour
{
    public string Kind { get; private set; }
    public int Health;
    public int ScoreValue { get; private set; }
    public float Speed { get; private set; }
    public int Damage { get; private set; }
    public Transform Target { get; private set; }
    public Vector3 Origin { get; private set; }
    private IEnemyState state;

    public string StateName { get { return state == null ? "None" : state.Name; } }

    public void Init(string kind, int health, float speed, int damage, int scoreValue, Transform target)
    {
        Kind = kind;
        Health = health;
        Speed = speed;
        Damage = damage;
        ScoreValue = scoreValue;
        Target = target;
        Origin = transform.position;
        SetState(new PatrolState(this));
    }

    public void SetState(IEnemyState next)
    {
        string from = state == null ? "None" : state.Name;
        if (state != null) state.Exit();
        state = next;
        Debug.Log(name + ": " + from + " -> " + next.Name);
        state.Enter();
    }

    public float DistanceToTarget() { return Vector3.Distance(transform.position, Target.position); }

    private void Update() { if (state != null) state.Update(); }
}

public class PatrolState : IEnemyState
{
    private Enemy e;
    private float dir = 1f;
    public PatrolState(Enemy enemy) { e = enemy; }
    public string Name { get { return "Patrol"; } }
    public void Enter() { }
    public void Exit() { }

    public void Update()
    {
        Vector3 p = e.transform.position;
        if (p.x - e.Origin.x > 2f) dir = -1f;
        else if (p.x - e.Origin.x < -2f) dir = 1f;
        e.transform.position = new Vector3(p.x + dir * e.Speed * Time.deltaTime, p.y, p.z);
        if (e.DistanceToTarget() < 3f) e.SetState(new AttackState(e));
    }
}

public class AttackState : IEnemyState
{
    private Enemy e;
    private float timer;
    public AttackState(Enemy enemy) { e = enemy; }
    public string Name { get { return "Attack"; } }
    public void Enter() { timer = 0.5f; }
    public void Exit() { }

    public void Update()
    {
        float d = e.DistanceToTarget();
        if (d > 4.5f) { e.SetState(new PatrolState(e)); return; }
        if (d > 1.3f)
            e.transform.position = Vector3.MoveTowards(e.transform.position, e.Target.position, e.Speed * 1.5f * Time.deltaTime);
        timer -= Time.deltaTime;
        if (timer <= 0f && d <= 1.6f && GameManager.Instance.PlayerHealth > 0)
        {
            timer = 2.0f;
            Debug.Log(e.name + " attacks the player (-" + e.Damage + ")");
            GameManager.Instance.DamagePlayer(e.Damage);
        }
    }
}

// ---------- Factory: створення ворогів за типом ----------
public class EnemyFactory
{
    private int counter;

    public Enemy Create(string type, Vector3 position, Transform target)
    {
        PrimitiveType shape;
        Color color;
        float size;
        int health, damage, score;
        float speed;
        switch (type)
        {
            case "Goblin":
                shape = PrimitiveType.Sphere; color = new Color(0.2f, 0.7f, 0.3f); size = 0.9f;
                health = 30; speed = 1.5f; damage = 3; score = 10;
                break;
            case "Orc":
                shape = PrimitiveType.Cube; color = new Color(0.8f, 0.25f, 0.25f); size = 1.3f;
                health = 60; speed = 1.0f; damage = 6; score = 25;
                break;
            default:
                Debug.Log("EnemyFactory: unknown type " + type);
                return null;
        }
        counter++;
        GameObject go = GameObject.CreatePrimitive(shape);
        go.name = type + " " + counter;
        go.transform.position = new Vector3(position.x, size * 0.5f, position.z);
        go.transform.localScale = new Vector3(size, size, size);
        go.GetComponent<Renderer>().material.color = color;
        Enemy enemy = go.AddComponent<Enemy>();
        enemy.Init(type, health, speed, damage, score, target);
        Debug.Log("EnemyFactory: created " + go.name + " (HP " + health + ")");
        return enemy;
    }
}

// ---------- Command: дії гравця з історією та відміною ----------
public interface ICommand
{
    string Name { get; }
    void Execute();
    void Undo();
}

public class MoveCommand : ICommand
{
    private Transform player;
    private Vector3 delta;
    private string label;
    public MoveCommand(string label, Transform player, Vector3 delta) { this.label = label; this.player = player; this.delta = delta; }
    public string Name { get { return "Move " + label; } }
    public void Execute() { player.position += delta; }
    public void Undo() { player.position -= delta; }
}

public class AttackCommand : ICommand
{
    private Enemy target;
    private int damage;
    private int healthBefore;
    private bool killed;
    public AttackCommand(Enemy target, int damage) { this.target = target; this.damage = damage; }
    public string Name { get { return "Attack " + target.name; } }

    public void Execute()
    {
        healthBefore = target.Health;
        target.Health = Mathf.Max(0, target.Health - damage);
        killed = target.Health == 0;
        Debug.Log(target.name + " HP: " + healthBefore + " -> " + target.Health);
        if (killed)
        {
            target.gameObject.SetActive(false);
            GameManager.Instance.AddScore(target.ScoreValue);
        }
    }

    public void Undo()
    {
        target.Health = healthBefore;
        if (killed)
        {
            target.gameObject.SetActive(true);
            GameManager.Instance.AddScore(-target.ScoreValue);
        }
        Debug.Log(target.name + " HP restored: " + target.Health);
    }
}

public class CommandInvoker
{
    private Stack<ICommand> history = new Stack<ICommand>();

    public int Count { get { return history.Count; } }

    public void Execute(ICommand command)
    {
        command.Execute();
        history.Push(command);
        Debug.Log("Execute: " + command.Name);
    }

    public bool UndoLast()
    {
        if (history.Count == 0)
        {
            Debug.Log("Undo: history is empty");
            return false;
        }
        ICommand command = history.Pop();
        command.Undo();
        Debug.Log("Undo: " + command.Name);
        return true;
    }

    public List<string> Names()
    {
        List<string> names = new List<string>();
        foreach (ICommand c in history) names.Add(c.Name);
        names.Reverse();
        return names;
    }
}

// ---------- Facade: єдиний вхід у систему ----------
public class GameFacade
{
    private GameManager manager;
    private EnemyFactory factory = new EnemyFactory();
    private CommandInvoker invoker = new CommandInvoker();
    private Transform player;
    private List<Enemy> enemies = new List<Enemy>();
    private Vector3[] spawnPoints =
    {
        new Vector3(-3.5f, 0f, 3.0f), new Vector3(3.8f, 0f, 5.2f), new Vector3(0f, 0f, 5.5f), new Vector3(-4.0f, 0f, 5.0f)
    };
    private int spawnIndex;

    public GameFacade()
    {
        GameObject playerObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        playerObject.name = "Player";
        playerObject.transform.position = new Vector3(0f, 0.5f, 0f);
        playerObject.GetComponent<Renderer>().material.color = new Color(0.2f, 0.5f, 0.95f);
        player = playerObject.transform;

        manager = new GameObject("GameManager").AddComponent<GameManager>();
        new GameObject("UIManager").AddComponent<UIManager>();
    }

    public void StartGame() { manager.StartGame(); }

    public void SpawnEnemy(string type)
    {
        Vector3 point = spawnPoints[spawnIndex % spawnPoints.Length];
        spawnIndex++;
        Enemy enemy = factory.Create(type, point, player);
        if (enemy == null) return;
        enemies.Add(enemy);
        manager.ReportSpawn(enemy.name);
    }

    public void MovePlayer(string label, Vector3 direction)
    {
        invoker.Execute(new MoveCommand(label, player, direction));
    }

    public void Attack()
    {
        Enemy nearest = null;
        float best = 2.5f;
        foreach (Enemy e in enemies)
        {
            if (!e.gameObject.activeSelf) continue;
            float d = Vector3.Distance(player.position, e.transform.position);
            if (d <= best) { best = d; nearest = e; }
        }
        if (nearest == null) { Debug.Log("Attack: no enemy in range"); return; }
        invoker.Execute(new AttackCommand(nearest, 15));
    }

    public void UndoLastAction() { invoker.UndoLast(); }

    public List<string> History() { return invoker.Names(); }

    public string Describe()
    {
        string text = "Player (" + player.position.x.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + ", "
            + player.position.z.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + ")";
        foreach (Enemy e in enemies)
            text += "   " + e.name + ": " + (e.gameObject.activeSelf ? e.StateName + ", HP " + e.Health : "defeated");
        return text;
    }
}

// =================== Клієнт: працює лише через GameFacade ===================
public class Lab21_GameArchitecture : MonoBehaviour
{
    private GameFacade game;

    private IEnumerator Start()
    {
        Camera.main.transform.position = new Vector3(0f, 9f, -6f);
        Camera.main.transform.rotation = Quaternion.Euler(60f, 0f, 0f);
        game = new GameFacade();

        Debug.Log("--- GameFacade.StartGame() ---");
        game.StartGame();
        yield return new WaitForSeconds(0.8f);

        Debug.Log("--- GameFacade.SpawnEnemy() ---");
        game.SpawnEnemy("Goblin");
        yield return new WaitForSeconds(0.6f);
        game.SpawnEnemy("Orc");
        yield return new WaitForSeconds(0.6f);
        game.SpawnEnemy("Dragon");
        yield return new WaitForSeconds(2.0f);

        Debug.Log("--- Player moves (commands) ---");
        game.MovePlayer("Forward", Vector3.forward);
        yield return new WaitForSeconds(0.5f);
        game.MovePlayer("Forward", Vector3.forward);
        yield return new WaitForSeconds(0.5f);
        game.MovePlayer("Forward", Vector3.forward);
        yield return new WaitForSeconds(0.5f);
        game.MovePlayer("Left", Vector3.left);
        yield return new WaitForSeconds(2.5f);

        Debug.Log("--- Player attacks (commands) ---");
        game.Attack();
        yield return new WaitForSeconds(0.7f);
        game.Attack();
        yield return new WaitForSeconds(0.7f);

        Debug.Log("--- GameFacade.UndoLastAction() ---");
        game.UndoLastAction();
        yield return new WaitForSeconds(0.8f);

        Debug.Log("--- Action history ---");
        List<string> names = game.History();
        for (int i = 0; i < names.Count; i++) Debug.Log((i + 1) + ". " + names[i]);
        Debug.Log("--- use the buttons ---");
    }

    private void OnGUI()
    {
        if (game == null) return;
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 24;
        GUI.skin.label.fontSize = 24;
        if (GUI.Button(new Rect(20, 96, 220, 46), "Spawn Goblin")) game.SpawnEnemy("Goblin");
        if (GUI.Button(new Rect(250, 96, 220, 46), "Spawn Orc")) game.SpawnEnemy("Orc");
        if (GUI.Button(new Rect(480, 96, 220, 46), "Attack")) game.Attack();
        if (GUI.Button(new Rect(710, 96, 260, 46), "Undo last action")) game.UndoLastAction();
        if (GUI.Button(new Rect(20, 150, 150, 46), "Forward")) game.MovePlayer("Forward", Vector3.forward);
        if (GUI.Button(new Rect(180, 150, 150, 46), "Back")) game.MovePlayer("Back", Vector3.back);
        if (GUI.Button(new Rect(340, 150, 150, 46), "Left")) game.MovePlayer("Left", Vector3.left);
        if (GUI.Button(new Rect(500, 150, 150, 46), "Right")) game.MovePlayer("Right", Vector3.right);
        GUI.Label(new Rect(20, 206, 1240, 40), game.Describe());
    }
}
