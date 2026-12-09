using System;
using TMPro;
using UnityEngine;

public class CountScore : MonoBehaviour
{
    public GameObject bird;
    public GameObject pipeSpawn;
    public TMP_Text scoreText;
    private int score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
        scoreText.text = "0";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddScore()
    {
       
        score += 1;
        scoreText.text = score.ToString();
        
        
    }



    

}
