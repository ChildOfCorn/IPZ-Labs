using UnityEngine;

// Лабораторна робота № 7. Наслідування та поліморфізм

// Базовий клас
public class Character
{
    public string name;
    public int health;

    public Character(string n, int hp)
    {
        name = n;
        health = hp;
    }

    public virtual void ShowInfo()
    {
        Debug.Log("Character: " + name + ", health = " + health);
    }

    // virtual: похідні класи можуть перевизначити цей метод
    public virtual void Action()
    {
        Debug.Log(name + " does something");
    }

    // Звичайний метод (не virtual): для демонстрації різниці override та new
    public void Greet()
    {
        Debug.Log("Hello from Character " + name);
    }
}

public class Warrior : Character
{
    public int strength;

    // base(...) викликає конструктор базового класу
    public Warrior(string n, int hp, int str) : base(n, hp)
    {
        strength = str;
    }

    public void Attack()
    {
        Debug.Log(name + " attacks with strength " + strength);
    }

    public override void ShowInfo()
    {
        base.ShowInfo();                       // спільна частина з базового класу
        Debug.Log("  strength = " + strength); // власна частина
    }

    public override void Action()
    {
        Debug.Log("Warrior attacks!");
    }

    // new приховує метод базового класу, але не перевизначає його
    public new void Greet()
    {
        Debug.Log("Hello from Warrior " + name);
    }
}

public class Mage : Character
{
    public int mana;

    public Mage(string n, int hp, int m) : base(n, hp)
    {
        mana = m;
    }

    public void CastSpell()
    {
        Debug.Log(name + " casts a spell, mana left = " + (mana - 10));
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Debug.Log("  mana = " + mana);
    }

    public override void Action()
    {
        Debug.Log("Mage casts a spell!");
    }
}

// Поглиблене завдання: Healer
public class Healer : Character
{
    public int healingPower;

    public Healer(string n, int hp, int power) : base(n, hp)
    {
        healingPower = power;
    }

    public void Heal()
    {
        Debug.Log("Healing ally...");
    }

    public override void Action()
    {
        Debug.Log("Healer restores " + healingPower + " HP!");
    }
}

// Самостійна робота: Vehicle, Car, Bicycle
public class Vehicle
{
    public string name;

    public Vehicle(string n)
    {
        name = n;
    }

    public virtual void Move()
    {
        Debug.Log(name + " starts moving");   // спільна частина логіки
    }
}

public class Car : Vehicle
{
    public int EnginePower { get; set; }

    public Car(string n, int power) : base(n)
    {
        EnginePower = power;
    }

    public override void Move()
    {
        base.Move();
        Debug.Log("  drives on the road, engine " + EnginePower + " hp");
    }
}

public class Bicycle : Vehicle
{
    public int NumberOfGears { get; set; }

    public Bicycle(string n, int gears) : base(n)
    {
        NumberOfGears = gears;
    }

    public override void Move()
    {
        base.Move();
        Debug.Log("  pedals along the path, " + NumberOfGears + " gears");
    }
}

public class Lab7_Inheritance : MonoBehaviour
{
    void Start()
    {
        // 1-2. Похідні класи та їхні методи
        Debug.Log("--- derived classes ---");
        Warrior warrior = new Warrior("Arthur", 120, 15);
        Mage mage = new Mage("Merlin", 80, 50);
        warrior.Attack();
        mage.CastSpell();

        // 3. override: базовий тип посилається на похідний об'єкт
        Debug.Log("--- override: Action() ---");
        Character c = new Warrior("Conan", 150, 20);
        c.Action();

        // 4. base.ShowInfo() усередині перевизначеного методу
        Debug.Log("--- base.ShowInfo() ---");
        warrior.ShowInfo();
        mage.ShowInfo();

        // override проти new
        Debug.Log("--- override vs new ---");
        Character viaBase = new Warrior("Rex", 100, 10);
        Warrior viaOwn = new Warrior("Rex", 100, 10);
        viaBase.Greet();   // new не змінює виклик через базовий тип
        viaOwn.Greet();
        viaBase.Action();  // override змінює виклик навіть через базовий тип

        // Можна створити й об'єкт самого базового класу
        Debug.Log("--- base class object ---");
        Character plain = new Character("Villager", 30);
        plain.ShowInfo();
        plain.Action();

        // 5-6. Поліморфізм: масив Character[] із різними об'єктами
        Debug.Log("--- polymorphism: Character[] ---");
        Healer healer = new Healer("Lia", 70, 25);
        Character[] team = { warrior, mage, healer };
        foreach (Character member in team)
        {
            member.Action();
        }
        healer.Heal();

        // Самостійна робота: Vehicle[]
        Debug.Log("--- self-work: Vehicle[] ---");
        Vehicle[] vehicles = { new Car("Car", 150), new Bicycle("Bicycle", 21) };
        foreach (Vehicle v in vehicles)
        {
            v.Move();
        }
    }
}
