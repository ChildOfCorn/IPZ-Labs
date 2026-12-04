using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Лабораторна робота № 8. Інтерфейси та абстрактні класи

// Інтерфейс: контракт, який клас зобов'язаний виконати
public interface IDamageable
{
    void TakeDamage(int amount);
}

public class Enemy : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log("Enemy took " + amount + " damage!");
    }
}

public class Player : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log("Player lost HP: -" + amount);
    }
}

public class Boss : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log("Boss enraged! Damage " + amount + " only made him stronger");
    }
}

// Абстрактний клас: частина методів реалізована, частина абстрактна
public abstract class Weapon
{
    public string name;

    public Weapon(string n)
    {
        name = n;
    }

    // Абстрактний метод: тіла немає, його мають перевизначити нащадки
    public abstract void Attack();

    // Звичайний метод із готовою реалізацією
    public void ShowInfo()
    {
        Debug.Log("Weapon: " + name);
    }
}

public class Sword : Weapon
{
    public Sword() : base("Sword") { }

    public override void Attack()
    {
        Debug.Log("Swing sword!");
    }
}

public class Bow : Weapon
{
    public Bow() : base("Bow") { }

    public override void Attack()
    {
        Debug.Log("Shoot arrow!");
    }
}

// Поглиблене завдання: два інтерфейси в одному класі
public interface IMovable
{
    void Move();
}

public interface IAttackable
{
    void Attack();
}

public class Character : IMovable, IAttackable
{
    public void Move()
    {
        Debug.Log("Character moves forward");
    }

    public void Attack()
    {
        Debug.Log("Character attacks the target");
    }
}

// Самостійна робота 1 і 4
public interface IInteractable
{
    void Interact();
}

public class Door : IInteractable
{
    public void Interact()
    {
        Debug.Log("The door creaks and opens");
    }
}

public class Chest : IInteractable
{
    public void Interact()
    {
        Debug.Log("The chest is opened: 50 gold inside");
    }
}

public class NPC : IInteractable
{
    public void Interact()
    {
        Debug.Log("NPC: Hello, traveler!");
    }

    // Власний метод, якого немає в інтерфейсі
    public void Talk()
    {
        Debug.Log("NPC: The road to the castle is dangerous.");
    }
}

// Самостійна робота 2 і 3: абстрактний клас Shape
public abstract class Shape
{
    public abstract double GetArea();
}

public class Circle : Shape
{
    public double radius;

    public Circle(double r)
    {
        radius = r;
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

public class Rectangle : Shape
{
    public double width;
    public double height;

    public Rectangle(double w, double h)
    {
        width = w;
        height = h;
    }

    public override double GetArea()
    {
        return width * height;
    }
}

public class Lab8_Interfaces : MonoBehaviour
{
    void Start()
    {
        // 1-3. Три реалізації IDamageable, виклик через спільний тип
        Debug.Log("--- interface IDamageable ---");
        IDamageable[] targets = { new Enemy(), new Player(), new Boss() };
        foreach (IDamageable t in targets)
        {
            t.TakeDamage(10);
        }

        // 4-5. Абстрактний клас Weapon та його нащадки
        Debug.Log("--- abstract class Weapon ---");
        Sword sword = new Sword();
        Bow bow = new Bow();
        sword.ShowInfo();
        sword.Attack();
        bow.ShowInfo();
        bow.Attack();

        // 6. Поліморфізм: List<IDamageable> і Weapon[]
        Debug.Log("--- List<IDamageable> ---");
        List<IDamageable> list = new List<IDamageable> { new Player(), new Enemy(), new Boss() };
        foreach (IDamageable d in list)
        {
            d.TakeDamage(25);
        }

        Debug.Log("--- Weapon[] ---");
        Weapon[] arsenal = { new Sword(), new Bow() };
        foreach (Weapon w in arsenal)
        {
            w.Attack();
        }

        // 7. Клас, що реалізує два інтерфейси
        Debug.Log("--- IMovable and IAttackable ---");
        Character hero = new Character();
        hero.Move();
        hero.Attack();
        IMovable asMovable = hero;     // той самий об'єкт через вужчий інтерфейс
        asMovable.Move();

        // Самостійна робота 1: IInteractable
        Debug.Log("--- self-work: IInteractable ---");
        IInteractable[] things = { new Door(), new Chest() };
        foreach (IInteractable item in things)
        {
            item.Interact();
        }

        // Самостійна робота 2 і 3: Shape[]
        Debug.Log("--- self-work: Shape[] ---");
        Shape[] shapes = { new Circle(2), new Rectangle(3, 4) };
        foreach (Shape s in shapes)
        {
            Debug.Log(s.GetType().Name + " area = " + s.GetArea().ToString("F2", CultureInfo.InvariantCulture));
        }

        // Самостійна робота 4: NPC
        Debug.Log("--- self-work: NPC ---");
        NPC npc = new NPC();
        npc.Interact();
        npc.Talk();
    }
}
