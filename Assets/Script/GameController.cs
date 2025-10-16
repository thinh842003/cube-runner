using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public GameObject Obstacle;

    public float spawnTime;
    float temp_spawnTime;

    int Score;
    bool isGameover;

    UIManager temp_UI;
    // Start is called before the first frame update
    void Start()
    {
        temp_spawnTime = 0;
        temp_UI = FindObjectOfType<UIManager>();
        temp_UI.SetScoreText("Score: " + Score);
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameover)
        {
            temp_spawnTime = 0;
            temp_UI.ShowGameoverPanel(true);
            return;
        }

        temp_spawnTime -= Time.deltaTime;

        if(temp_spawnTime <= 0)
        {
            CreateObstacle();
            temp_spawnTime = spawnTime;
        }
    }

    public void CreateObstacle()
    {
        float randomPosYOfObs = Random.Range(-2.6f, -0.55f);

        Vector2 spawnPos = new Vector2(10f, randomPosYOfObs);

        if (Obstacle)
        {
            Instantiate(Obstacle, spawnPos, Quaternion.identity);
        }
    }

    public void Replay()
    {
        SceneManager.LoadScene("GamePlay");
    }

    public void SetScore(int score)
    {
        Score = score;
    }

    public int GetScore()
    {
        return Score;
    }

    public void IncrementScore()
    {
        if (isGameover)
            return;

        Score++;
        temp_UI.SetScoreText("Score: " + Score);
    }

    public void SetGameover(bool stateGameover)
    {
        isGameover = stateGameover;
    }

    public bool GetGameover()
    {
        return isGameover;
    }
}
