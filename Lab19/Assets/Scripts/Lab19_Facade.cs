using System.Collections;
using UnityEngine;

// Лабораторна робота № 19. Патерн Facade

// ---------- Підсистеми гри ----------
public class AudioSystem
{
    public void PlayMusic(string track) { Debug.Log("Playing background music: " + track + "..."); }
    public void StopMusic() { Debug.Log("Stopping music..."); }
    public void PlaySfx(string name) { Debug.Log("Sound effect: " + name); }
}

public class SaveSystem
{
    private int savedLevel = 3;
    public void SaveGame() { Debug.Log("Game saved! (level " + savedLevel + ")"); }
    public void LoadGame() { Debug.Log("Game loaded! (level " + savedLevel + ")"); }
}

public class UISystem
{
    public string Banner = "";
    public string Hud = "";

    public void ShowMainMenu() { Banner = "Main Menu displayed"; Debug.Log("Main Menu displayed"); }
    public void ShowMessage(string text) { Banner = text; Debug.Log("UI message: " + text); }
    public void UpdateHud(int playerHp, int enemyHp)
    {
        Hud = "Player HP: " + playerHp + "    Enemy HP: " + enemyHp;
        Debug.Log("UI: " + Hud);
    }
}

// Додано пізніше: підключається лише у фасаді, клієнтський код не змінювався
public class AnalyticsSystem
{
    public void Track(string eventName) { Debug.Log("Analytics event: " + eventName); }
}

// ---------- Facade для запуску й завершення гри ----------
public class GameFacade
{
    private AudioSystem audio = new AudioSystem();
    private SaveSystem save = new SaveSystem();
    private UISystem ui = new UISystem();
    private AnalyticsSystem analytics = new AnalyticsSystem();

    public UISystem UI { get { return ui; } }
    public AudioSystem Audio { get { return audio; } }

    public void StartGame()
    {
        audio.PlayMusic("menu_theme");
        ui.ShowMainMenu();
        save.LoadGame();
        analytics.Track("game_start");
        Debug.Log("Game started through Facade");
    }

    public void ExitGame()
    {
        save.SaveGame();
        audio.StopMusic();
        analytics.Track("game_exit");
        Debug.Log("Game exited through Facade");
    }
}

// =================== Самостійна робота: системи бою ===================
// Анімація: короткий «удар» (колір і розмір), потім об'єкт повертається до звичайного вигляду
public class AnimationSystem : MonoBehaviour
{
    private GameObject target;
    private Color baseColor;
    private float until;

    public void Play(GameObject go, string clip, Color flash)
    {
        Restore();
        target = go;
        baseColor = go.GetComponent<Renderer>().material.color;
        go.GetComponent<Renderer>().material.color = flash;
        go.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
        until = Time.time + 0.35f;
        Debug.Log("Animation: " + go.name + " plays " + clip);
    }

    private void Restore()
    {
        if (target == null) return;
        target.GetComponent<Renderer>().material.color = baseColor;
        target.transform.localScale = new Vector3(1f, 1f, 1f);
        target = null;
    }

    private void Update()
    {
        if (target != null && Time.time >= until) Restore();
    }
}

public class DamageSystem
{
    public int Calculate(int attack, int defense)
    {
        int damage = Mathf.Max(1, attack - defense);
        Debug.Log("Damage: " + attack + " - " + defense + " = " + damage);
        return damage;
    }
}

public class Combatant
{
    public string Name;
    public GameObject Body;
    public int Hp;
    public int Attack;
    public int Defense;
}

// ---------- Facade для бою ----------
public class BattleFacade
{
    private AnimationSystem animation;
    private AudioSystem audio;
    private DamageSystem damage = new DamageSystem();
    private UISystem ui;
    private Combatant player, enemy;

    public BattleFacade(AnimationSystem animation, AudioSystem audio, UISystem ui, Combatant player, Combatant enemy)
    {
        this.animation = animation;
        this.audio = audio;
        this.ui = ui;
        this.player = player;
        this.enemy = enemy;
    }

    public void StartBattle()
    {
        audio.PlayMusic("battle_theme");
        ui.ShowMessage("Battle started: " + player.Name + " vs " + enemy.Name);
        ui.UpdateHud(player.Hp, enemy.Hp);
        Debug.Log("Battle started through Facade");
    }

    public void PlayerAttack() { Hit(player, enemy, new Color(1f, 0.9f, 0.2f)); }
    public void EnemyAttack() { Hit(enemy, player, new Color(1f, 0.4f, 0.1f)); }

    private void Hit(Combatant from, Combatant to, Color flash)
    {
        animation.Play(from.Body, "attack", flash);
        audio.PlaySfx("hit");
        to.Hp = Mathf.Max(0, to.Hp - damage.Calculate(from.Attack, to.Defense));
        ui.UpdateHud(player.Hp, enemy.Hp);
    }

    public void EndBattle()
    {
        audio.StopMusic();
        ui.ShowMessage("Battle finished");
        Debug.Log("Battle finished through Facade");
    }
}

// =================== GameController: клієнт ===================
public class Lab19_Facade : MonoBehaviour
{
    private GameFacade game = new GameFacade();
    private BattleFacade battle;
    private AnimationSystem animation;
    private Combatant player, enemy;
    private DamageSystem directDamage = new DamageSystem();
    private int directCalls;

    private IEnumerator Start()
    {
        animation = gameObject.AddComponent<AnimationSystem>();
        player = MakeCombatant("Player", PrimitiveType.Cube, -2.2f, new Color(0.2f, 0.5f, 0.95f), 100, 30, 10);
        enemy = MakeCombatant("Enemy", PrimitiveType.Sphere, 2.2f, new Color(0.85f, 0.25f, 0.25f), 80, 20, 5);
        battle = new BattleFacade(animation, game.Audio, game.UI, player, enemy);

        Debug.Log("--- GameFacade: StartGame() ---");
        game.StartGame();
        yield return new WaitForSeconds(1f);

        Debug.Log("--- BattleFacade: StartBattle() ---");
        battle.StartBattle();
        yield return new WaitForSeconds(1f);

        Debug.Log("--- BattleFacade: attacks ---");
        battle.PlayerAttack();
        yield return new WaitForSeconds(0.8f);
        battle.EnemyAttack();
        yield return new WaitForSeconds(0.8f);

        Debug.Log("--- BattleFacade: EndBattle() ---");
        battle.EndBattle();
        yield return new WaitForSeconds(0.8f);

        Debug.Log("--- use the buttons or Escape ---");
    }

    private Combatant MakeCombatant(string name, PrimitiveType shape, float x, Color color, int hp, int attack, int defense)
    {
        GameObject go = GameObject.CreatePrimitive(shape);
        go.name = name;
        go.transform.position = new Vector3(x, 0.5f, 0f);
        go.GetComponent<Renderer>().material.color = color;
        return new Combatant { Name = name, Body = go, Hp = hp, Attack = attack, Defense = defense };
    }

    // Те саме, що PlayerAttack(), але без фасаду: клієнт знає про всі підсистеми
    private void PlayerAttackDirect()
    {
        directCalls++;
        animation.Play(player.Body, "attack", new Color(1f, 0.9f, 0.2f));
        game.Audio.PlaySfx("hit");
        enemy.Hp = Mathf.Max(0, enemy.Hp - directDamage.Calculate(player.Attack, enemy.Defense));
        game.UI.UpdateHud(player.Hp, enemy.Hp);
        Debug.Log("Direct calls used: " + directCalls + " (4 subsystem calls each)");
    }

    private void OnGUI()
    {
        if (battle == null) return;
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 24;
        GUI.skin.label.fontSize = 28;

        Event ev = Event.current;
        if (ev != null && ev.type == EventType.KeyDown && ev.keyCode == KeyCode.Escape) game.ExitGame();

        GUI.Label(new Rect(20, 8, 1200, 44), game.UI.Banner);
        GUI.Label(new Rect(20, 52, 1200, 44), game.UI.Hud);
        if (GUI.Button(new Rect(20, 110, 280, 50), "Start game")) game.StartGame();
        if (GUI.Button(new Rect(310, 110, 280, 50), "Start battle")) battle.StartBattle();
        if (GUI.Button(new Rect(600, 110, 280, 50), "End battle")) battle.EndBattle();
        if (GUI.Button(new Rect(890, 110, 280, 50), "Exit game (Esc)")) game.ExitGame();
        if (GUI.Button(new Rect(20, 170, 280, 50), "Attack (facade)")) battle.PlayerAttack();
        if (GUI.Button(new Rect(310, 170, 280, 50), "Enemy attack")) battle.EnemyAttack();
        if (GUI.Button(new Rect(600, 170, 280, 50), "Attack (direct calls)")) PlayerAttackDirect();
    }
}
