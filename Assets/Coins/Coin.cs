using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Coin : MonoBehaviour,ICollectable
{
    private CoinManager coinManager;
    private bool isCollected = false;
    public int scoreValue = 10; // 默认分值，可以在 Inspector 中调整
    void Start()
    {
        coinManager = FindObjectOfType<CoinManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollected(GameObject collector)
    {
        

        // 假币特殊提示（根据自身分数值判断）
        if (scoreValue < 0) Debug.Log("小心假币！");
        if (isCollected) { Debug.Log("已经收集过，忽略"); return; }
        isCollected = true;
        if (coinManager != null)
        {
            
            coinManager.CollectCoin(this, scoreValue);  
        }else
        {
           
            Destroy(gameObject);
        } 
        
    }
}

