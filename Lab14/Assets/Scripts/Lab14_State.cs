using System.Collections;
using UnityEngine;

// Лабораторна робота № 14. Патерн State

// ---------- Інтерфейс стану ----------
public interface IState
{
    void Enter();
    void Update();
    void Exit();
}

// ---------- Context: гравець ----------
public class Player : MonoBehaviour
{
    private IState currentState;

    public string StateName
    {
        get { return currentState == null ? "None" : currentState.GetType().Name; }
    }

    public void SetState(IState newState)
    {
        currentState?.Exit();       // спочатку вихід зі старого стану
        currentState = newState;
        currentState.Enter();       // потім вхід у новий
    }

    private void Update()
    {
        currentState?.Update();
    }
}

// ---------- Стани гравця ----------
public class IdleState : IState
{
    private float timer;
    private bool reported;

    public void Enter() { timer = 0f; reported = false; Debug.Log("Enter Idle"); }

    public void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f && !reported)
        {
            reported = true;
            Debug.Log("Waiting...");   // повідомлення один раз за вхід у стан
        }
    }

    public void Exit() => Debug.Log("Exit Idle");
}

public class RunState : IState
{
    private Player owner;
    private float timer;
    private bool reported;

    public RunState(Player owner) { this.owner = owner; }

    public void Enter() { timer = 0f; reported = false; Debug.Log("Start Running"); }

    public void Update()
    {
        owner.transform.Translate(3f * Time.deltaTime, 0f, 0f);
        if (owner.transform.position.x > 6f)
        {
            owner.transform.position = new Vector3(-6f, owner.transform.position.y, owner.transform.position.z);
        }
        timer += Time.deltaTime;
        if (timer >= 1f && !reported)
        {
            reported = true;
            Debug.Log("Running forward");
        }
    }

    public void Exit() => Debug.Log("Stop Running");
}

public class JumpState : IState
{
    private Player owner;
    private float time;
    private const float Duration = 0.8f;

    public JumpState(Player owner) { this.owner = owner; }

    public void Enter() { time = 0f; Debug.Log("Jump!"); }

    public void Update()
    {
        time += Time.deltaTime;
        float y = 0.5f + 2f * Mathf.Sin(Mathf.PI * Mathf.Min(time / Duration, 1f));
        owner.transform.position = new Vector3(owner.transform.position.x, y, owner.transform.position.z);
        if (time >= Duration)
        {
            Debug.Log("Landed");
            owner.SetState(new IdleState());   // стан сам переводить гравця в Idle
        }
    }

    public void Exit()
    {
        owner.transform.position = new Vector3(owner.transform.position.x, 0.5f, owner.transform.position.z);
        Debug.Log("Exit Jump");
    }
}

// ---------- Самостійна робота: FSM ворога ----------
public class Enemy : MonoBehaviour
{
    public Transform target;
    public float chaseRange = 5f;
    public float attackRange = 1.5f;
    public string animation = "";      // умовна анімація, яку Exit() зупиняє
    private IState currentState;
    private Renderer rend;

    public string StateName
    {
        get { return currentState == null ? "None" : currentState.GetType().Name; }
    }

    public float Distance()
    {
        return Vector3.Distance(transform.position, target.position);
    }

    public void Play(string anim, Color color)
    {
        animation = anim;
        if (rend == null) rend = GetComponent<Renderer>();
        rend.material.color = color;
    }

    public void Stop()
    {
        animation = "";
    }

    public void SetState(IState newState)
    {
        string from = StateName;
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
        Debug.Log("Transition: " + from + " -> " + StateName + " (distance " + Distance().ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + ")");
    }

    private void Update()
    {
        currentState?.Update();
    }
}

public class PatrolState : IState
{
    private Enemy e;
    private float dir = 1f;

    public PatrolState(Enemy e) { this.e = e; }

    public void Enter()
    {
        e.Play("walk", new Color(0.2f, 0.8f, 0.2f));
        Debug.Log("Enemy: Enter Patrol, animation = " + e.animation);
    }

    public void Update()
    {
        e.transform.Translate(dir * 1.5f * Time.deltaTime, 0f, 0f);
        if (e.transform.position.x > 3f) dir = -1f;
        if (e.transform.position.x < -3f) dir = 1f;
        if (e.Distance() < e.chaseRange) e.SetState(new ChaseState(e));
    }

    public void Exit()
    {
        e.Stop();   // зупинка анімації при виході зі стану
        Debug.Log("Enemy: Exit Patrol, animation stopped");
    }
}

public class ChaseState : IState
{
    private Enemy e;

    public ChaseState(Enemy e) { this.e = e; }

    public void Enter()
    {
        e.Play("run", new Color(0.95f, 0.8f, 0.1f));
        Debug.Log("Enemy: Enter Chase, animation = " + e.animation);
    }

    public void Update()
    {
        e.transform.position = Vector3.MoveTowards(e.transform.position, e.target.position, 3f * Time.deltaTime);
        float d = e.Distance();
        if (d < e.attackRange) e.SetState(new AttackState(e));
        else if (d > e.chaseRange) e.SetState(new PatrolState(e));
    }

    public void Exit()
    {
        e.Stop();
        Debug.Log("Enemy: Exit Chase, animation stopped");
    }
}

public class AttackState : IState
{
    private Enemy e;
    private float timer;

    public AttackState(Enemy e) { this.e = e; }

    public void Enter()
    {
        timer = 0f;
        e.Play("attack", new Color(0.9f, 0.15f, 0.15f));
        Debug.Log("Enemy: Enter Attack, animation = " + e.animation);
    }

    public void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            timer -= 1f;
            Debug.Log("Enemy attacks the target!");
        }
        if (e.Distance() > e.attackRange * 1.5f) e.SetState(new ChaseState(e));
    }

    public void Exit()
    {
        e.Stop();
        Debug.Log("Enemy: Exit Attack, animation stopped");
    }
}

// ---------- Демонстрація ----------
public class Lab14_State : MonoBehaviour
{
    private Player player;
    private Enemy enemy;
    private Transform target;

    private IEnumerator Start()
    {
        // Гравець: куб зліва
        GameObject pg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pg.name = "Player";
        pg.transform.position = new Vector3(-4f, 0.5f, -1f);
        pg.GetComponent<Renderer>().material.color = new Color(0.2f, 0.5f, 0.95f);
        player = pg.AddComponent<Player>();

        // Ціль і ворог
        GameObject tg = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        tg.name = "Target";
        tg.transform.position = new Vector3(9f, 0.5f, 2f);
        target = tg.transform;
        GameObject eg = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        eg.name = "Enemy";
        eg.transform.position = new Vector3(0f, 1f, 2f);
        enemy = eg.AddComponent<Enemy>();
        enemy.target = target;

        Debug.Log("--- Player states: Idle, Run, Jump ---");
        player.SetState(new IdleState());
        yield return new WaitForSeconds(1.2f);
        player.SetState(new RunState(player));
        yield return new WaitForSeconds(1.3f);
        player.SetState(new JumpState(player));
        yield return new WaitForSeconds(1.4f);

        Debug.Log("--- Enemy FSM: Patrol, Chase, Attack ---");
        enemy.SetState(new PatrolState(enemy));
        yield return new WaitForSeconds(1.5f);
        Debug.Log("Target moves closer");
        target.position = new Vector3(5f, 0.5f, 2f);
        yield return new WaitForSeconds(4f);
        Debug.Log("Target moves away");
        target.position = new Vector3(-9f, 0.5f, 2f);
    }

    private void SetPlayer(string name)
    {
        if (player == null) return;
        if (name == "Idle") player.SetState(new IdleState());
        if (name == "Run") player.SetState(new RunState(player));
        if (name == "Jump") player.SetState(new JumpState(player));
    }

    // Клавіші та кнопки (IMGUI): I, R, Space
    private void OnGUI()
    {
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 24;
        GUI.skin.label.fontSize = 28;
        Event ev = Event.current;
        if (ev != null && ev.type == EventType.KeyDown)
        {
            if (ev.keyCode == KeyCode.I) SetPlayer("Idle");
            if (ev.keyCode == KeyCode.R) SetPlayer("Run");
            if (ev.keyCode == KeyCode.Space) SetPlayer("Jump");
        }
        if (player == null || enemy == null) return;
        GUI.Label(new Rect(30, 10, 800, 40), "Player state: " + player.StateName + "   Enemy state: " + enemy.StateName);
        if (GUI.Button(new Rect(30, 60, 190, 55), "Idle (I)")) SetPlayer("Idle");
        if (GUI.Button(new Rect(235, 60, 190, 55), "Run (R)")) SetPlayer("Run");
        if (GUI.Button(new Rect(440, 60, 190, 55), "Jump (Space)")) SetPlayer("Jump");
        if (GUI.Button(new Rect(30, 130, 290, 55), "Target near")) target.position = new Vector3(2f, 0.5f, 2f);
        if (GUI.Button(new Rect(335, 130, 290, 55), "Target far")) target.position = new Vector3(-9f, 0.5f, 2f);
    }
}
