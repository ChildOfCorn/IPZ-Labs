using System;
using UnityEngine;
using System.Globalization;

// Лабораторна робота № 5. Методи та параметри
public class Lab5_Methods : MonoBehaviour
{
    // Метод без параметрів і без результату
    static void Hello()
    {
        Debug.Log("Hello, World!");
    }

    // Метод з параметром
    static void GreetUser(string name)
    {
        Debug.Log("Hello, " + name + "!");
    }

    // Метод, що повертає значення
    static int Multiply(int a, int b)
    {
        return a * b;
    }

    // out-параметр: метод зобов'язаний присвоїти йому значення
    static void Square(int value, out int result)
    {
        result = value * value;
    }

    // ref-параметр: змінна має бути ініціалізована до виклику, метод змінює її
    static void AddBonus(ref int points, int bonus)
    {
        points += bonus;
    }

    // Метод з циклом і умовою: сума парних елементів масиву
    static int SumEven(int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers)
        {
            if (n % 2 == 0) sum += n;
        }
        return sum;
    }

    // Поглиблене завдання: мінімум, максимум і середнє з трьох чисел
    static int Min3(int a, int b, int c)
    {
        int min = a;
        if (b < min) min = b;
        if (c < min) min = c;
        return min;
    }

    static int Max3(int a, int b, int c)
    {
        int max = a;
        if (b > max) max = b;
        if (c > max) max = c;
        return max;
    }

    static double Average3(int a, int b, int c)
    {
        return (a + b + c) / 3.0;
    }

    // Самостійна робота 1: чи є число простим
    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0) return false;
        }
        return true;
    }

    // Самостійна робота 2: найбільший елемент масиву
    static int MaxOfArray(int[] array)
    {
        int max = array[0];
        foreach (int x in array)
        {
            if (x > max) max = x;
        }
        return max;
    }

    // Самостійна робота 3: кількість голосних літер (англійські та українські)
    static int CountVowels(string text)
    {
        string vowels = "aeiouAEIOU" + "аеєиіїоуюяАЕЄИІЇОУЮЯ";
        int count = 0;
        foreach (char ch in text)
        {
            if (vowels.IndexOf(ch) >= 0) count++;
        }
        return count;
    }

    // Самостійна робота 4: таблиця множення для заданого числа
    static void PrintTable(int n)
    {
        for (int i = 1; i <= 10; i++)
        {
            Debug.Log(n + " x " + i + " = " + (n * i));
        }
    }

    void Start()
    {
        Debug.Log("--- methods without and with parameters ---");
        Hello();
        GreetUser("Anna");
        GreetUser("Bohdan");
        GreetUser("Ira");

        Debug.Log("--- return value ---");
        int product = Multiply(6, 7);
        Debug.Log("Multiply(6, 7) = " + product);

        Debug.Log("--- out and ref ---");
        int squared;
        Square(9, out squared);
        Debug.Log("Square(9) = " + squared);
        int points = 100;
        AddBonus(ref points, 25);
        Debug.Log("Points after bonus = " + points);

        Debug.Log("--- SumEven ---");
        int[] numbers = { 1, 2, 3, 4, 5, 6 };
        Debug.Log("SumEven([1, 2, 3, 4, 5, 6]) = " + SumEven(numbers));

        Debug.Log("--- Min3, Max3, Average3 ---");
        Debug.Log("Numbers: 7, 3, 12");
        Debug.Log("Min = " + Min3(7, 3, 12));
        Debug.Log("Max = " + Max3(7, 3, 12));
        Debug.Log("Average = " + Average3(7, 3, 12).ToString("F2", CultureInfo.InvariantCulture));

        Debug.Log("--- self-work 1: IsPrime ---");
        int[] candidates = { 1, 2, 15, 17, 97 };
        foreach (int c in candidates)
        {
            Debug.Log(c + " is prime: " + IsPrime(c));
        }

        Debug.Log("--- self-work 2: MaxOfArray ---");
        int[] data = { 14, 91, 33, 58, 7 };
        Debug.Log("Max of [14, 91, 33, 58, 7] = " + MaxOfArray(data));

        Debug.Log("--- self-work 3: CountVowels ---");
        Debug.Log("\"Hello Unity\" has " + CountVowels("Hello Unity") + " vowels");
        Debug.Log("\"Programming in C Sharp\" has " + CountVowels("Programming in C Sharp") + " vowels");

        Debug.Log("--- self-work 4: PrintTable(7) ---");
        PrintTable(7);
    }
}
