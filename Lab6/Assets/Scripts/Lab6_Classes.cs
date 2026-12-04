using System.Globalization;
using UnityEngine;

// Лабораторна робота № 6. Класи та об'єкти

// Крок 1-4: клас Student із публічними полями, методом і конструктором
public class Student
{
    public string name;
    public int age;
    public double grade;

    // Конструктор без параметрів (потрібен для кроку 1: поля задаються окремо)
    public Student() { }

    // Конструктор із параметрами: ініціалізація об'єкта під час створення
    public Student(string n, int a, double g)
    {
        name = n;
        age = a;
        grade = g;
    }

    // Метод класу: виводить дані про студента
    public void ShowInfo()
    {
        Debug.Log("Name: " + name + ", Age: " + age + ", Grade: " + grade.ToString("F1", CultureInfo.InvariantCulture));
    }
}

// Крок 5: інкапсуляція. Поля private, доступ через властивості get/set
public class StudentSafe
{
    private string name;
    private int age;
    private double grade;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set
        {
            // У set можна перевіряти значення: від'ємний вік не приймаємо
            if (value > 0) age = value;
            else Debug.Log("Age must be positive, value " + value + " ignored");
        }
    }

    public double Grade
    {
        get { return grade; }
        set { grade = value; }
    }
}

// Поглиблене завдання: прямокутник
public class Rectangle
{
    public double width;
    public double height;

    public Rectangle(double w, double h)
    {
        width = w;
        height = h;
    }

    // Повертає площу прямокутника
    public double CalculateArea()
    {
        return width * height;
    }
}

// Самостійна робота 1 і 3: клас Car (властивості, метод Drive, конструктор)
public class Car
{
    public string Brand { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }

    public Car(string brand, int year, int mileage)
    {
        Brand = brand;
        Year = year;
        Mileage = mileage;
    }

    // Збільшує пробіг на задану кількість кілометрів
    public void Drive(int km)
    {
        Mileage += km;
        Debug.Log(Brand + " drove " + km + " km, mileage = " + Mileage);
    }
}

// Самостійна робота 2: клас Book
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public void DisplayInfo()
    {
        Debug.Log("\"" + Title + "\" by " + Author + ", " + Year);
    }
}

public class Lab6_Classes : MonoBehaviour
{
    void Start()
    {
        // 1-2. Об'єкт із присвоєнням значень полям
        Debug.Log("--- class Student: fields ---");
        Student s1 = new Student();
        s1.name = "Anna";
        s1.age = 19;
        s1.grade = 4.5;
        Debug.Log("Name: " + s1.name + ", Age: " + s1.age + ", Grade: " + s1.grade.ToString("F1", CultureInfo.InvariantCulture));

        // 3. Виклик методу ShowInfo()
        Debug.Log("--- method ShowInfo() ---");
        s1.ShowInfo();

        // 4. Об'єкти, створені через конструктор
        Debug.Log("--- constructor ---");
        Student s2 = new Student("Bohdan", 20, 4.0);
        Student s3 = new Student("Ira", 18, 4.8);
        s2.ShowInfo();
        s3.ShowInfo();

        // 5. Інкапсуляція через властивості
        Debug.Log("--- encapsulation: properties ---");
        StudentSafe safe = new StudentSafe();
        safe.Name = "Oleh";
        safe.Age = 21;
        safe.Grade = 3.9;
        Debug.Log("Name = " + safe.Name + ", Age = " + safe.Age + ", Grade = " + safe.Grade.ToString("F1", CultureInfo.InvariantCulture));
        safe.Age = -5;   // set відхилить некоректне значення
        Debug.Log("Age after invalid value = " + safe.Age);

        // 6. Кілька об'єктів у масиві та цикл foreach
        Debug.Log("--- array of students: foreach ---");
        Student[] group = { s1, s2, s3 };
        foreach (Student st in group)
        {
            st.ShowInfo();
        }

        // 7. Поглиблене завдання: Rectangle
        Debug.Log("--- Rectangle.CalculateArea() ---");
        Rectangle[] shapes = { new Rectangle(3, 5), new Rectangle(4, 4), new Rectangle(2.5, 6) };
        foreach (Rectangle r in shapes)
        {
            Debug.Log(r.width.ToString("0.0", CultureInfo.InvariantCulture) + " x " + r.height.ToString("0.0", CultureInfo.InvariantCulture)
                + ": area = " + r.CalculateArea().ToString("0.0", CultureInfo.InvariantCulture));
        }

        // Самостійна робота 1 і 3: Car
        Debug.Log("--- self-work: Car ---");
        Car car = new Car("Toyota", 2018, 85000);
        Debug.Log("Car: " + car.Brand + ", " + car.Year + ", mileage = " + car.Mileage);
        car.Drive(120);
        car.Drive(80);

        // Самостійна робота 2 і 4: Book у циклі
        Debug.Log("--- self-work: Book ---");
        Book[] books =
        {
            new Book("Kobzar", "Taras Shevchenko", 1840),
            new Book("The Hobbit", "J. R. R. Tolkien", 1937),
            new Book("Clean Code", "Robert Martin", 2008)
        };
        foreach (Book b in books)
        {
            b.DisplayInfo();
        }
    }
}
