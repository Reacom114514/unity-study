using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject gameUI;
    public GameObject winPanel;
    public GameState currentState;
    public static bool isGamePlaying=false;
    public EnemyManager enemyManager;
    public SetDifficulty currentDifficulty;

    public enum GameState
    {
        Menu,
        Playing,
        Win,
        Over
    };
    public enum SetDifficulty
    {
        easy,
        normal,
        hard
    };


    // Start is called before the first frame update
    void Start()
    {
        currentDifficulty=SetDifficulty.easy;
        currentState = GameState.Menu;
        startPanel.SetActive(true);
        gameUI.SetActive(false);
        winPanel.SetActive(false);
        isGamePlaying = false;
    }
    public void StartGame()
    {

        enemyManager.ClearAllEnemies();
        enemyManager.SpawnEnemiesByDifficulty(currentDifficulty);
        currentState = GameState.Playing;
        startPanel.SetActive(false);
        gameUI.SetActive(true);
        winPanel.SetActive(false);
        isGamePlaying = true;
    }
    public void WinGame()
    {
        currentState = GameState.Win;
        startPanel.SetActive(false);
        gameUI.SetActive(false);
        winPanel.SetActive(true);
        isGamePlaying = false;
    }
    public void GameOver()
    {
        currentState = GameState.Over;
        currentState = GameState.Over;
        startPanel.SetActive(false);
        gameUI.SetActive(false);
        winPanel.SetActive(false);
        isGamePlaying = false;

    }
    public void SetEasy()
    {
        currentDifficulty=SetDifficulty.easy;
    }

    public void SetNormal()
    {
        currentDifficulty = SetDifficulty.normal;
    }

    public void SetHard()
    {
        currentDifficulty = SetDifficulty.hard;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
