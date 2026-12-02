using UnityEngine;

public class manager : MonoBehaviour
{
    
    private int score;
    public void GameOver()
    {
        Debug.Log("Game over you lost hahahhaha.");
    }
    public void IncreaseScore()
    {
        score++;
    }
    
}
