using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;
    public GameObject gameOverScreen;
    public BirdScript bird;
    public PipeSpawnScript spawner;

    [ContextMenu("Increase Score")]
    public void AddScore()
    {
        if (!bird.isBirdAlive) return;

        playerScore += 1;
        scoreText.text = playerScore.ToString();
    }

     public void RestartGame()
    {
        playerScore = 0;
        scoreText.text = playerScore.ToString();
        gameOverScreen.SetActive(false);
        spawner.ResetSpawner();
        bird.ResetBird();
    }

    public void GameOver()
    {
        gameOverScreen.SetActive(true);
    }

}
