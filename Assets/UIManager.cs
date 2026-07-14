using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    private ScoreManager scoreManager;
    public TextMeshProUGUI scoreText;
    // Start is called before the first frame update
    void Start()
    {
        scoreManager = FindObjectOfType<ScoreManager>();
        if (scoreManager != null)
        {
            // 订阅事件
            scoreManager.OnScoreChanged += UpdateScoreText;
            scoreManager.OnScoreReach100+= OnScoreReached100;
        }
        else
        {
            Debug.LogError("UIManager: 未找到 ScoreManager！");
        }
    }
    private void UpdateScoreText(int newScore)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + newScore;
        }

    }
    private void OnScoreReached100(int score)
    {
            Debug.Log("分数达到100了");   
    }
    private void OnDestroy()
    {
        if (scoreManager != null)
        {
            scoreManager.OnScoreChanged -= UpdateScoreText;
            scoreManager.OnScoreReach100-= OnScoreReached100;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
