using UnityEngine;

// Лабораторна робота № 16. Патерн Decorator

// ---------- Component ----------
public interface IWeapon
{
    string Description { get; }
    int Damage { get; }
    Color Tint { get; }
    void Attack();
}

// ---------- ConcreteComponent ----------
public class BasicWeapon : IWeapon
{
    public string Description { get { return "Sword"; } }
    public int Damage { get { return 10; } }
    public Color Tint { get { return new Color(0.75f, 0.75f, 0.75f); } }
    public void Attack() => Debug.Log("Sword attack!");
}

// ---------- Decorator: зберігає обгорнуту зброю ----------
public abstract class WeaponDecorator : IWeapon
{
    protected IWeapon inner;

    protected WeaponDecorator(IWeapon inner) { this.inner = inner; }

    public virtual string Description { get { return inner.Description; } }
    public virtual int Damage { get { return inner.Damage; } }
    public virtual Color Tint { get { return inner.Tint; } }
    public virtual void Attack() { inner.Attack(); }
}

// ---------- ConcreteDecorator ----------
public class FireDecorator : WeaponDecorator
{
    public FireDecorator(IWeapon inner) : base(inner) { }
    public override string Description { get { return inner.Description + " + Fire"; } }
    public override int Damage { get { return inner.Damage + 5; } }
    public override Color Tint { get { return Color.Lerp(inner.Tint, new Color(1f, 0.25f, 0.1f), 0.6f); } }

    public override void Attack()
    {
        inner.Attack();
        Debug.Log("...and adds fire damage!");
    }
}

public class IceDecorator : WeaponDecorator
{
    public IceDecorator(IWeapon inner) : base(inner) { }
    public override string Description { get { return inner.Description + " + Ice"; } }
    public override int Damage { get { return inner.Damage + 3; } }
    public override Color Tint { get { return Color.Lerp(inner.Tint, new Color(0.2f, 0.85f, 1f), 0.6f); } }

    public override void Attack()
    {
        inner.Attack();
        Debug.Log("...and slows the enemy!");
    }
}

public class PoisonDecorator : WeaponDecorator
{
    public PoisonDecorator(IWeapon inner) : base(inner) { }
    public override string Description { get { return inner.Description + " + Poison"; } }
    public override int Damage { get { return inner.Damage + 2; } }
    public override Color Tint { get { return Color.Lerp(inner.Tint, new Color(0.3f, 0.9f, 0.2f), 0.6f); } }

    public override void Attack()
    {
        inner.Attack();
        Debug.Log("...and poisons the target!");
    }
}

// ---------- Самостійна робота: броня ----------
public interface IArmor
{
    string Description { get; }
    int Defense { get; }
    int Hp { get; }
    void TakeHit(int damage);
    void Heal(int amount);
    void Tick();
}

public class BasicArmor : IArmor
{
    private int hp = 100;
    public string Description { get { return "Armor"; } }
    public int Defense { get { return 5; } }
    public int Hp { get { return hp; } }

    public void TakeHit(int damage)
    {
        int taken = Mathf.Max(0, damage - Defense);
        hp = Mathf.Max(0, hp - taken);
        Debug.Log("Armor takes " + taken + " damage, HP = " + hp);
    }

    public void Heal(int amount) { hp = Mathf.Min(100, hp + amount); }
    public void Tick() { }
}

public abstract class ArmorDecorator : IArmor
{
    protected IArmor inner;

    protected ArmorDecorator(IArmor inner) { this.inner = inner; }

    public virtual string Description { get { return inner.Description; } }
    public virtual int Defense { get { return inner.Defense; } }
    public virtual int Hp { get { return inner.Hp; } }
    public virtual void TakeHit(int damage) { inner.TakeHit(damage); }
    public virtual void Heal(int amount) { inner.Heal(amount); }
    public virtual void Tick() { inner.Tick(); }
}

public class MagicShieldDecorator : ArmorDecorator
{
    public MagicShieldDecorator(IArmor inner) : base(inner) { }
    public override string Description { get { return inner.Description + " + Magic shield"; } }
    public override int Defense { get { return inner.Defense + 10; } }

    public override void TakeHit(int damage)
    {
        Debug.Log("Magic shield absorbs 10 damage");
        inner.TakeHit(Mathf.Max(0, damage - 10));
    }
}

public class RegenerationDecorator : ArmorDecorator
{
    public RegenerationDecorator(IArmor inner) : base(inner) { }
    public override string Description { get { return inner.Description + " + Regeneration"; } }

    public override void Tick()
    {
        inner.Tick();
        inner.Heal(5);
        Debug.Log("Regeneration: +5 HP, HP = " + inner.Hp);
    }
}

// ---------- Демонстрація ----------
public class Lab16_Decorator : MonoBehaviour
{
    private bool fire, ice, poison, shield, regen;
    private IWeapon weapon;
    private BasicArmor baseArmor = new BasicArmor();
    private IArmor armor;
    private Renderer weaponView;
    private Renderer armorView;

    // Ланцюжок декораторів збирається з прапорців; вимкнення просто не додає декоратор
    private void Rebuild()
    {
        IWeapon w = new BasicWeapon();
        if (fire) w = new FireDecorator(w);
        if (ice) w = new IceDecorator(w);
        if (poison) w = new PoisonDecorator(w);
        weapon = w;
        IArmor a = baseArmor;
        if (shield) a = new MagicShieldDecorator(a);
        if (regen) a = new RegenerationDecorator(a);
        armor = a;
        if (weaponView != null) weaponView.material.color = weapon.Tint;
        if (armorView != null)
        {
            Color c = new Color(0.55f, 0.55f, 0.6f);
            if (shield) c = Color.Lerp(c, new Color(0.3f, 0.6f, 1f), 0.6f);
            if (regen) c = Color.Lerp(c, new Color(0.3f, 0.9f, 0.4f), 0.5f);
            armorView.material.color = c;
        }
    }

    private void Start()
    {
        GameObject wg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wg.name = "Weapon";
        wg.transform.position = new Vector3(-2.5f, 1f, 0f);
        wg.transform.localScale = new Vector3(0.5f, 2.5f, 0.5f);
        weaponView = wg.GetComponent<Renderer>();
        GameObject ag = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ag.name = "Armor";
        ag.transform.position = new Vector3(2.5f, 1f, 0f);
        ag.transform.localScale = new Vector3(2f, 2f, 2f);
        armorView = ag.GetComponent<Renderer>();
        Rebuild();

        Debug.Log("--- BasicWeapon ---");
        weapon.Attack();

        Debug.Log("--- Fire and Ice decorators ---");
        IWeapon sword = new BasicWeapon();
        IWeapon fireSword = new FireDecorator(sword);
        IWeapon iceFireSword = new IceDecorator(fireSword);
        iceFireSword.Attack();
        Debug.Log("Description: " + iceFireSword.Description + ", damage = " + iceFireSword.Damage);

        Debug.Log("--- one more decorator on top ---");
        IWeapon poisonIceFire = new PoisonDecorator(iceFireSword);
        poisonIceFire.Attack();
        Debug.Log("Description: " + poisonIceFire.Description + ", damage = " + poisonIceFire.Damage);

        Debug.Log("--- Armor ---");
        Debug.Log(armor.Description + ", defense = " + armor.Defense);
        armor.TakeHit(30);
        shield = true;
        Rebuild();
        Debug.Log(armor.Description + ", defense = " + armor.Defense);
        armor.TakeHit(30);
        regen = true;
        Rebuild();
        Debug.Log(armor.Description + ", defense = " + armor.Defense);
        armor.Tick();
        armor.Tick();

        Debug.Log("--- decorators are switched off ---");
        shield = false;
        regen = false;
        Rebuild();
        Debug.Log(armor.Description + ", defense = " + armor.Defense + ", HP = " + armor.Hp);
    }

    private string Mark(bool on) { return on ? "ON" : "OFF"; }

    // Кнопки (IMGUI): вмикання й вимикання декораторів
    private void OnGUI()
    {
        float k = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
        GUI.skin.button.fontSize = 22;
        GUI.skin.label.fontSize = 24;
        if (weapon == null) return;
        GUI.Label(new Rect(20, 8, 1200, 36), "Weapon: " + weapon.Description + " (damage " + weapon.Damage + ")");
        GUI.Label(new Rect(20, 44, 1200, 36), "Armor: " + armor.Description + " (defense " + armor.Defense + ", HP " + armor.Hp + ")");
        if (GUI.Button(new Rect(20, 90, 200, 50), "Fire: " + Mark(fire))) { fire = !fire; Rebuild(); }
        if (GUI.Button(new Rect(230, 90, 200, 50), "Ice: " + Mark(ice))) { ice = !ice; Rebuild(); }
        if (GUI.Button(new Rect(440, 90, 200, 50), "Poison: " + Mark(poison))) { poison = !poison; Rebuild(); }
        if (GUI.Button(new Rect(650, 90, 200, 50), "Attack")) weapon.Attack();
        if (GUI.Button(new Rect(20, 150, 200, 50), "Shield: " + Mark(shield))) { shield = !shield; Rebuild(); }
        if (GUI.Button(new Rect(230, 150, 200, 50), "Regen: " + Mark(regen))) { regen = !regen; Rebuild(); }
        if (GUI.Button(new Rect(440, 150, 200, 50), "Enemy hit (30)")) armor.TakeHit(30);
        if (GUI.Button(new Rect(650, 150, 200, 50), "Tick")) armor.Tick();
    }
}
