using TMPro;
using UnityEngine;

public class FinalScoreUi : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI deathsText;   
    [SerializeField] TextMeshProUGUI finalText;

    void Start()
    {
        
        ScoreManager m = ScoreManager.instance;
        if (m == null) return;

        scoreText.text = m.Puntos.ToString();
        timeText.text = m.Segundos.ToString();
        deathsText.text = DeathCounter.Deaths.ToString();
        finalText.text = m.Total.ToString();
    }
}
