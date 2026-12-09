
using TMPro;

using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TimerCounter timer;
    [SerializeField] PlayerScore score;

    public static ScoreManager instance;

    public int Puntos { get; private set; }
    public int Segundos { get; private set; }
    public int Muertes { get; private set; }
    public int Total { get; private set; }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (score == null || timer == null) return;

        Puntos = score.scoreCount;
        Segundos = timer.ExactSecondos;
        Muertes = DeathCounter.Deaths;
        Total = CalculateFinalScore();
    }

    public int CalculateFinalScore()
    {
        int total = score.scoreCount;

        if (timer.ExactSecondos < 120)
            total += 100;

        total -= DeathCounter.Deaths * 200;
        return total;
    }
    public void finalScore()
    {
        
        timer.Stop();
        Puntos = score.scoreCount;
        Segundos = timer.ExactSecondos;
        Muertes = DeathCounter.Deaths;
        Total = CalculateFinalScore();

    }
}
