using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    private int actualScore = 0;

    public int scoreCount => actualScore;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool addPoint(int points)
    {
        actualScore += points;
        return true;
    }

}
