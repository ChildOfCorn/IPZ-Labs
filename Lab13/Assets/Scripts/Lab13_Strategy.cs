using System.Collections;
using UnityEngine;

// Лабораторна робота № 13. Патерн Strategy

// ---------- Стратегії атаки ----------
public interface IAttackStrategy
{
    void Attack();
}

public class MeleeAttack : IAttackStrategy
{
    public void Attack() => Debug.Log("Player attacks with sword!");
}

public class RangedAttack : IAttackStrategy
{
    public void Attack() => Debug.Log("Player shoots an arrow!");
}

public class MagicAttack : IAttackStrategy
{
    public void Attack() => Debug.Log("Player casts a fireball!");
}

// Нова стратегія: клас Player при цьому не змінюється
public class PoisonAttack : IAttackStrategy
{
    public void Attack() => Debug.Log("Player throws a poison flask!");
}

// Context: використовує стратегію, але не знає, яка саме вона
public class Player
{
    private IAttackStrategy attackStrategy;

    public void SetStrategy(IAttackStrategy strategy)
    {
        attackStrategy = strategy;
        Debug.Log("Strategy selected: " + strategy.GetType().Name);
    }

    public void Attack()
    {
        attackStrategy?.Attack();
    }
}

// ---------- Варіант через ScriptableObject: стратегію можна підставити в Inspector ----------
public abstract class AttackStrategySO : ScriptableObject
{
    public abstract void Attack(GameObject owner);
}

public class SlashSO : AttackStrategySO
{
    public override void Attack(GameObject owner) => Debug.Log(owner.name + ": slash!");
}

public class FireballSO : AttackStrategySO
{
    public override void Attack(GameObject owner) => Debug.Log(owner.name + ": fireball!");
}

public class StrategyHolder : MonoBehaviour
{
    public AttackStrategySO strategy;

    public void Attack()
    {
        strategy.Attack(gameObject);
    }
}

// ---------- Самостійна робота: стратегії руху ворогів ----------
public interface IMovementStrategy
{
    void Move(Transform t, float dt);
}

public class SlowWalk : IMovementStrategy
{
    public void Move(Transform t, float dt) { t.Translate(1f * dt, 0f, 0f); }
}

public class FastRun : IMovementStrategy
{
    public void Move(Transform t, float dt) { t.Translate(4f * dt, 0f, 0f); }
}

// Рух ривками: раз на секунду стрибок на 3 одиниці
public class Dash : IMovementStrategy
{
    private float timer;
    public void Move(Transform t, float dt)
    {
        timer += dt;
        if (timer >= 1f)
        {
            timer = 0f;
            t.Translate(3f, 0f, 0f);
        }
    }
}

public class EnemyMover : MonoBehaviour
{
    private IMovementStrategy movement;

    public void SetMovement(IMovementStrategy strategy)
    {
        movement = strategy;
        Debug.Log(name + " moves with " + strategy.GetType().Name);
    }

    private void Update()
    {
        if (movement == null) return;
        movement.Move(transform, Time.deltaTime);
        if (transform.position.x > 8f)   // повернення на початок
        {
            transform.position = new Vector3(-8f, transform.position.y, transform.position.z);
        }
    }
}

// ---------- Демонстрація ----------
public class Lab13_Strategy : MonoBehaviour
{
    private Player player = new Player();
    private EnemyMover[] enemies = new EnemyMover[3];
    private int movementShift = 0;
    private string lastAttack = "none";

    private IMovementStrategy NewMovement(int index)
    {
        switch (index % 3)
        {
            case 0: return new SlowWalk();
            case 1: return new FastRun();
            default: return new Dash();
        }
    }

    private IEnumerator Start()
    {
        // 1. Стратегії атаки
        Debug.Log("--- attack strategies ---");
        player.SetStrategy(new MeleeAttack());
        player.Attack();
        player.SetStrategy(new RangedAttack());
        player.Attack();
        player.SetStrategy(new MagicAttack());
        player.Attack();

        // 2. Нова стратегія без змін у класі Player
        Debug.Log("--- new strategy: Player is not changed ---");
        player.SetStrategy(new PoisonAttack());
        player.Attack();
        lastAttack = "PoisonAttack";

        // 3. ScriptableObject
        Debug.Log("--- ScriptableObject strategies ---");
        StrategyHolder holder = new GameObject("Hero").AddComponent<StrategyHolder>();
        holder.strategy = ScriptableObject.CreateInstance<SlashSO>();
        holder.Attack();
        holder.strategy = ScriptableObject.CreateInstance<FireballSO>();   // заміна в процесі гри
        holder.Attack();

        // 4. Самостійна робота: рух ворогів
        Debug.Log("--- enemy movement strategies ---");
        string[] names = { "Enemy A", "Enemy B", "Enemy C" };
        for (int i = 0; i < 3; i++)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = names[i];
            go.transform.position = new Vector3(-7f, 0.5f + i * 1.6f, 0f);
            enemies[i] = go.AddComponent<EnemyMover>();
            enemies[i].SetMovement(NewMovement(i));
        }

        yield return new WaitForSeconds(2f);
        Debug.Log("--- movement strategies are changed at runtime ---");
        SwitchMovement();
    }

    private void SwitchMovement()
    {
        movementShift++;
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null) enemies[i].SetMovement(NewMovement(i + movementShift));
        }
    }

    private void Choose(IAttackStrategy s)
    {
        player.SetStrategy(s);
        lastAttack = s.GetType().Name;
    }

    // Кнопки на екрані (IMGUI): перемикання стратегій під час гри
    private void OnGUI()
    {
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 26;
        GUI.skin.label.fontSize = 30;
        GUI.Label(new Rect(30, 15, 800, 45), "Attack strategy: " + lastAttack);
        if (GUI.Button(new Rect(30, 70, 190, 60), "Melee")) Choose(new MeleeAttack());
        if (GUI.Button(new Rect(235, 70, 190, 60), "Ranged")) Choose(new RangedAttack());
        if (GUI.Button(new Rect(440, 70, 190, 60), "Magic")) Choose(new MagicAttack());
        if (GUI.Button(new Rect(645, 70, 190, 60), "Poison")) Choose(new PoisonAttack());
        if (GUI.Button(new Rect(30, 145, 400, 60), "Attack!")) player.Attack();
        if (GUI.Button(new Rect(445, 145, 390, 60), "Switch movement")) SwitchMovement();
    }
}
