using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScorePanel : MonoBehaviour
{

    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI score;

    //[SerializeField] private RawImage Cscore, Bscore, Ascore;

    private PlayerScore ScoreCount;


    void Start()
    {
        panel.SetActive(true);
        ScoreCount = FindObjectOfType<PlayerScore>(); 

        
        //Cscore.gameObject.SetActive(false);
        //Bscore.gameObject.SetActive(false);
        //Ascore.gameObject.SetActive(false);
    }

    void Update()
    {
        int puntos = ScoreCount.scoreCount;

        if (score != null) score.text = ScoreCount.scoreCount.ToString();

        //Ascore.gameObject.SetActive(puntos >= 500);
        //Bscore.gameObject.SetActive(puntos >= 200 && puntos < 500);
        //Cscore.gameObject.SetActive(puntos < 200);
    }
}
