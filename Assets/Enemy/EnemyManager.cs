using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyManager : MonoBehaviour
{
    public Sprite hurtSprite;
    public int EnemyCount = 0;
    public int EnemyHealth = 20;
    public GameObject enemyPrefab;
    public float ColdTime = 10f;


    // Start is called before the first frame update


    public void SpawnEnemiesByDifficulty(string difficulty)
    {
        switch(difficulty)
        {
            case "easy":
               
                break;
            case "hard":
              
                break;
            default:
             
                break;
        }
        StartCoroutine(SpawnEnemiesCoroutine());

    }
    private IEnumerator SpawnEnemiesCoroutine()
    {
        for (int i = 0; i < EnemyCount; i++)
        {
            
            float randomX = Random.Range(-10f, 10f);
            float randomY = Random.Range(-6f, 6f);
            Vector2 spawnPos = new Vector2(randomX, randomY);
            GameObject newEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            Debug.Log("Éú³ÉÁË enemy at: " + spawnPos);
            Enemy enemyScript = newEnemy.GetComponent<Enemy>();
            if (enemyScript != null)
                enemyScript.config.Health = EnemyHealth;
            yield return new WaitForSeconds(ColdTime);
        }

    }
    public void ClearAllEnemies()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        foreach (Enemy e in enemies) Destroy(e.gameObject);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


 
}
