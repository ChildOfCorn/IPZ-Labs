using UnityEngine;

public class DataTypes : MonoBehaviour
{
    public int health = 100;
    public float speed = 4.5f;
    public string playerName = "Hero";
    public bool isAlive = true;

    public int a = 12;
    public int b = 5;

    void Start()
    {
        Debug.Log("Name: " + playerName);
        Debug.Log("Health: " + health);
        Debug.Log("Speed: " + speed);
        Debug.Log("Is alive: " + isAlive);

        int sum = a + b;
        int difference = a - b;
        int product = a * b;
        Debug.Log("Sum: " + sum);
        Debug.Log("Difference: " + difference);
        Debug.Log("Product: " + product);

        bool healthPositive = health > 0;
        Debug.Log("Health > 0: " + healthPositive);

        string info = playerName + " has " + health + " HP";
        Debug.Log(info);
    }
}
