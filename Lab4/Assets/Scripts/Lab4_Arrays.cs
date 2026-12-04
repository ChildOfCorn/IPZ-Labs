using System;
using UnityEngine;
using System.Collections.Generic;
using System.Globalization;

// Лабораторна робота № 4. Масиви та колекції
public class Lab4_Arrays : MonoBehaviour
{
    void Start()
    {
        // 1. Масив із 5 цілих чисел, виведення через for
        Debug.Log("--- array: for ---");
        int[] numbers = new int[5];
        numbers[0] = 12;
        numbers[1] = 7;
        numbers[2] = 25;
        numbers[3] = 3;
        numbers[4] = 18;
        for (int i = 0; i < numbers.Length; i++)
        {
            Debug.Log("numbers[" + i + "] = " + numbers[i]);
        }

        // 2. Сума, середнє, найбільше та найменше значення
        Debug.Log("--- statistics ---");
        int sum = 0;
        int max = numbers[0];
        int min = numbers[0];
        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];
            if (numbers[i] > max) max = numbers[i];
            if (numbers[i] < min) min = numbers[i];
        }
        double average = (double)sum / numbers.Length;
        Debug.Log("Sum = " + sum);
        Debug.Log("Average = " + average.ToString("F1", CultureInfo.InvariantCulture));
        Debug.Log("Max = " + max);
        Debug.Log("Min = " + min);

        // 3. Масив рядків і foreach
        Debug.Log("--- array of strings: foreach ---");
        string[] names = { "Anna", "Bohdan", "Ira" };
        foreach (string name in names)
        {
            Debug.Log("Hello, " + name);
        }

        // 4. Список List<int>: Add, Count, Remove
        Debug.Log("--- List<int> ---");
        List<int> prices = new List<int>();
        prices.Add(10);
        prices.Add(20);
        prices.Add(15);
        prices.Add(30);
        prices.Add(5);
        Debug.Log("Count = " + prices.Count);
        prices.Remove(15);   // видаляє перше входження значення 15
        Debug.Log("After Remove(15): " + string.Join(", ", prices) + " (Count = " + prices.Count + ")");

        // 5. Пошук (Contains) і фільтрація
        Debug.Log("--- search and filter ---");
        if (prices.Contains(20)) Debug.Log("Value 20 found");
        if (!prices.Contains(99)) Debug.Log("Value 99 not found");
        List<int> results = new List<int>();
        foreach (int p in prices)
        {
            if (p > 10) results.Add(p);
        }
        Debug.Log("Greater than 10: " + string.Join(", ", results));

        // 6. Вихід за межі масиву (контрольне запитання 4)
        Debug.Log("--- index out of range ---");
        try
        {
            Debug.Log(numbers[5]);
        }
        catch (IndexOutOfRangeException)
        {
            Debug.Log("Error: index 5 is outside the array (valid indexes 0.." + (numbers.Length - 1) + ")");
        }

        // 7. Поглиблене завдання: 5 оцінок студента у списку
        Debug.Log("--- student grades ---");
        List<int> grades = new List<int> { 95, 88, 79, 91, 84 };
        int total = 0;
        foreach (int g in grades) total += g;
        double avgGrade = (double)total / grades.Count;
        string grade;
        if (avgGrade >= 85) grade = "Excellent";
        else if (avgGrade >= 70) grade = "Good";
        else if (avgGrade >= 50) grade = "Satisfactory";
        else grade = "Unsatisfactory";
        Debug.Log("Average = " + avgGrade.ToString("F1", CultureInfo.InvariantCulture) + " - Grade: " + grade);

        // Самостійна робота 1: найменше значення в масиві
        Debug.Log("--- self-work 1: minimum ---");
        int[] data = { 42, 17, 8, 56, 23 };
        int smallest = data[0];
        foreach (int d in data)
        {
            if (d < smallest) smallest = d;
        }
        Debug.Log("Minimum of [" + string.Join(", ", data) + "] = " + smallest);

        // Самостійна робота 2: 10 випадкових чисел і Sort()
        Debug.Log("--- self-work 2: random list and Sort() ---");
        System.Random rnd = new System.Random(42);   // фіксоване зерно, щоб результат повторювався
        List<int> randomList = new List<int>();
        for (int i = 0; i < 10; i++)
        {
            randomList.Add(rnd.Next(1, 100));
        }
        Debug.Log("Before: " + string.Join(", ", randomList));
        randomList.Sort();
        Debug.Log("After:  " + string.Join(", ", randomList));

        // Самостійна робота 3: сума парних чисел у масиві
        Debug.Log("--- self-work 3: sum of even numbers ---");
        int[] mixed = { 3, 8, 5, 12, 7, 20 };
        int evenSum = 0;
        foreach (int m in mixed)
        {
            if (m % 2 == 0) evenSum += m;
        }
        Debug.Log("Even sum of [" + string.Join(", ", mixed) + "] = " + evenSum);

        // Самостійна робота 4: об'єднання двох списків
        Debug.Log("--- self-work 4: merge two lists ---");
        List<int> first = new List<int> { 1, 2, 3 };
        List<int> second = new List<int> { 4, 5, 6 };
        List<int> merged = new List<int>(first);
        merged.AddRange(second);
        Debug.Log("Merged: " + string.Join(", ", merged) + " (Count = " + merged.Count + ")");
    }
}
