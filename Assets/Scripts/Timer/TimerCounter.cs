using TMPro;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UIElements.Experimental;

public class TimerCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;

    public static float elpasdedTime;

    public float exactTime => elpasdedTime;

    public int ExactSecondos=>Mathf.FloorToInt(exactTime);
    private bool isRunning=true;

   

    
    void Update()
    {

        if (!isRunning) return;
        elpasdedTime += Time.deltaTime;
        int minutes=Mathf.FloorToInt(elpasdedTime/60);
        int seconds=Mathf.FloorToInt(elpasdedTime%60);
        timerText.text=string.Format("{0:00}:{1:00}",minutes,seconds);
    }

    public void Stop() => isRunning = false;

    public static void ReiniciarTiempo() => elpasdedTime = 0;
}
