using System;
using UnityEngine;

// Лабораторна робота № 3. Умовні оператори та цикли
public class Lab3_ControlFlow : MonoBehaviour
{
    void Start()
    {
        // 1. if ... else: порівняння score з числом 10
        Debug.Log("--- if / else ---");
        int[] scores = { 15, 10, 3 };
        foreach (int score in scores)
        {
            if (score > 10)
            {
                Debug.Log("score = " + score + ": You win!");
            }
            else
            {
                Debug.Log("score = " + score + ": Try again");
            }
        }

        // 2. switch: повідомлення за рівнем складності
        Debug.Log("--- switch ---");
        int[] levels = { 1, 2, 3, 7 };
        foreach (int level in levels)
        {
            switch (level)
            {
                case 1:
                    Debug.Log("level " + level + ": Easy");
                    break;      // без break C# не дозволить "провалитися" в наступний блок
                case 2:
                    Debug.Log("level " + level + ": Medium");
                    break;
                case 3:
                    Debug.Log("level " + level + ": Hard");
                    break;
                default:
                    Debug.Log("level " + level + ": Invalid level");
                    break;
            }
        }

        // 3. Цикл for: числа від 1 до 5
        Debug.Log("--- for: 1..5 ---");
        for (int i = 1; i <= 5; i++)
        {
            Debug.Log("i = " + i);
        }

        // 4. Цикл while: ті самі числа у зворотному порядку
        Debug.Log("--- while: 5..1 ---");
        int n = 5;
        while (n >= 1)
        {
            Debug.Log("n = " + n);
            n--;
        }

        // 5. do ... while: "вводимо" числа, доки не буде 0 (в Unity введення імітуємо масивом)
        Debug.Log("--- do...while: input is simulated, 0 stops the loop ---");
        int[] inputs = { 7, 3, 0 };
        int index = 0;
        int number;
        int sumEntered = 0;
        do
        {
            number = inputs[index];
            index++;
            Debug.Log("You entered: " + number);
            sumEntered += number;
        } while (number != 0);
        Debug.Log("Sum of entered numbers = " + sumEntered);

        // 6. Поглиблене завдання: сума парних чисел від 1 до 50
        Debug.Log("--- sum of even numbers 1..50 ---");
        int sumEven = 0;
        for (int k = 1; k <= 50; k++)
        {
            if (k % 2 == 0)
            {
                sumEven += k;
            }
        }
        Debug.Log("Sum of even numbers = " + sumEven);

        // Самостійна робота 1: парне чи непарне
        Debug.Log("--- self-work 1: even or odd ---");
        int[] values = { 7, 12, 0 };
        foreach (int v in values)
        {
            if (v % 2 == 0) Debug.Log(v + " is even");
            else Debug.Log(v + " is odd");
        }

        // Самостійна робота 2: сума чисел від 1 до N
        Debug.Log("--- self-work 2: sum 1..N ---");
        int N = 10;
        int sumN = 0;
        for (int j = 1; j <= N; j++)
        {
            sumN += j;
        }
        Debug.Log("N = " + N + ", sum = " + sumN);

        // Самостійна робота 3: пора року за номером місяця (switch)
        Debug.Log("--- self-work 3: season by month ---");
        int[] months = { 1, 4, 7, 10, 13 };
        foreach (int month in months)
        {
            string season;
            switch (month)
            {
                case 12:
                case 1:
                case 2:
                    season = "Winter";
                    break;
                case 3:
                case 4:
                case 5:
                    season = "Spring";
                    break;
                case 6:
                case 7:
                case 8:
                    season = "Summer";
                    break;
                case 9:
                case 10:
                case 11:
                    season = "Autumn";
                    break;
                default:
                    season = "Invalid month";
                    break;
            }
            Debug.Log("month " + month + ": " + season);
        }

        // Самостійна робота 4: таблиця множення на 5
        Debug.Log("--- self-work 4: multiplication table for 5 ---");
        for (int m = 1; m <= 10; m++)
        {
            Debug.Log("5 x " + m + " = " + (5 * m));
        }
    }
}
