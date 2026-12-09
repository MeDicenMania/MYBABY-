using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FinalScoreUi : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI deathsText;   
    [SerializeField] TextMeshProUGUI finalText;
    [SerializeField] private RawImage Cscore, Bscore, Ascore;

    private void Awake()
    {
        Cscore.gameObject.SetActive(false);
        Bscore.gameObject.SetActive(false);
        Ascore.gameObject.SetActive(false);
    }
    void Start()
    {

        int puntos = PlayerScore.Puntos;
        int segundos = Mathf.FloorToInt(TimerCounter.elpasdedTime);
        int muertes = DeathCounter.Deaths;

        int total = puntos;
        if (segundos < 120) total += 100;
        total -= muertes * 50;

        scoreText.text = puntos.ToString();
        timeText.text = segundos.ToString();
        deathsText.text = muertes.ToString();
        finalText.text = total.ToString();

        Ascore.gameObject.SetActive(total >= 1000);
        Bscore.gameObject.SetActive(total >= 600 && total < 1000);
        Cscore.gameObject.SetActive(total < 200);
    }
}
