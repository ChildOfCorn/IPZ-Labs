using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public string enemyName = "Orc";
    public int attackPower = 15;
    public int health = 80;
    public float speed = 3.5f;

    public int playerDefense = 5;

    void Start()
    {
        int damage = attackPower * 2 - playerDefense;

        Debug.Log("Enemy " + enemyName + " deals " + damage + " damage");
        Debug.Log("Enemy " + enemyName + ": health " + health + ", speed " + speed);
        Debug.Log("Enemy is alive: " + (health > 0));
    }
}
