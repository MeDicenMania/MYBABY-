using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    private int actualScore = 0;

    public int scoreCount => actualScore;
    
    

    public bool addPoint(int points)
    {
        actualScore += points;
        return true;
    }

}
