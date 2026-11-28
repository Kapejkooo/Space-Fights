using UnityEngine;

[CreateAssetMenu (fileName = "new Unit", menuName = "Unit")]
public class Unit : ScriptableObject
{
    public int moveSpeed;
    public float attackSpeed;
    public int attack;
    public int health;

    public Sprite sprite;
}
