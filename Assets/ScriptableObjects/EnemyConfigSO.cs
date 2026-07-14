using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[CreateAssetMenu(fileName = "NewEnemyConfig", menuName = "Enemy/Enemy Config")]
public class EnemyConfigSO : ScriptableObject
{
    
    public string Name = "Enemy";
    public int Health = 0;
    public int Damage = 0;
    public float Speed = 0;
    public int Score = 0;
    public float AttackRange= 0;




}
