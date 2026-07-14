using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using TMPro;

public class CoinManager : MonoBehaviour
{
    private ScoreManager scoreManager; // 缓存引用
    public static int coinCount = 0;
    public TextMeshProUGUI coinCountText; // 显示金币数量的UI文本
    public int coinValue = 10; // 每个金币的分数值
    public int normalWeight = 80;
    public int fakeWeight = 10;
    public int bigWeight = 10;
    private int totalCollected = 0;

    void Start()
    {
        scoreManager = FindObjectOfType<ScoreManager>();
        coinCount = 0;
        while (coinCount<2)
        {
            SpawnNewCoin();
            totalCollected = 0;
            UpdateCollectedUI();

        }
        
        

    }
    void UpdateUI()
    {
        
    }

    public void CollectCoin(Coin coin,int scoreValue)
    {
        if (scoreManager != null)
            
            scoreManager.AddScore(scoreValue);
         
        Destroy(coin.gameObject);    // 销毁该金币
        coinCount--;                 // 计数减一
        totalCollected++;
        UpdateCollectedUI();
        SpawnNewCoin();              // 再生一个
    }

    public void SpawnNewCoin()
    {
        int totalWeight = normalWeight + fakeWeight + bigWeight;// 总权重
        int randomValue = Random.Range(0, totalWeight);   
        float randomX = Random.Range(-10f, 10f);
        float randomY = Random.Range(-6f, 6f);
        Vector2 spawnPos = new Vector2(randomX, randomY);

        if (randomValue < normalWeight)
        {
            Instantiate(scoreManager.coinPrefab, spawnPos, Quaternion.identity);
            
        }
        else if (randomValue < normalWeight + fakeWeight)
        {
            Instantiate(scoreManager.fakeCoinPrefab, spawnPos, Quaternion.identity);
            
        }
        else
        {
            Instantiate(scoreManager.BIGcoinPrefab, spawnPos, Quaternion.identity);
            
        }
        coinCount++;
        
        UpdateCollectedUI();
    }
    private void UpdateCollectedUI()
    {
        if(coinCountText != null)
            coinCountText.text="Collected:"+totalCollected.ToString();
    }
}