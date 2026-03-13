using UnityEngine;
using TMPro;

public class Scoreboard : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    int score = 0;

    [SerializeField] TMP_Text scoreboardText;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncreaseScore(int amount) //Without making it public classes can not access each other..
    //By making it public we will be able to access IncreaseScore Method from different classes...
    {
        score = score + amount;
        //Debug.Log(score);
        scoreboardText.text = score.ToString();
    }
}
