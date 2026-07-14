using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    
    public TextMeshProUGUI scoreText;
    public GameObject coinPrefab;
    public GameObject BIGcoinPrefab;
    public GameObject fakeCoinPrefab;
    public GameObject EnemyPrefab;
    public event System.Action<int> OnScoreChanged;
    public event Action<int> OnScoreReach100;
    void Start()
    {
   



    }

    public void AddScore(int value)
    {
        score += value;
        OnScoreChanged?.Invoke(score);// 触发事件通知UI更新
        Debug.Log("分数改变了 " + value + "，当前分数: " + score);
        Get100(score);
    }
    public void Get100(int score)
    {
        if(score>=100)
        {
            OnScoreReach100?.Invoke(score);
        }
    }

}
    
