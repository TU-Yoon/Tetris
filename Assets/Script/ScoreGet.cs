using UnityEngine;
using UnityEngine.UI;

public class ScoreGet : MonoBehaviour
{
    public Text scoreText;
    public BlockController blockController; // Reference to the BlockController script to access the score variable

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Score : " + blockController.score; // Update the score text to display the current score
    }
}