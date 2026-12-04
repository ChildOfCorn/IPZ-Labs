using UnityEngine;

// ScriptableObject як прототип: Instantiate() створює незалежну копію ресурсу
public class EnemyData : ScriptableObject
{
    public string title = "Goblin";
    public int health = 100;
    public Color color = new Color(0.2f, 0.7f, 0.3f);
}
