using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text bestTimeText;

    float time = 0f;
    float laptime = 0f;
    float besttime = Mathf.Infinity;
    bool isRunning = true;

    void Update()
    {
        if (!samyiill.canMove || !isRunning)
            return;

        time += Time.deltaTime;
        laptime += Time.deltaTime;

        
        int minute = (int)(time / 60);
        int second = (int)(time % 60);
        int milli = (int)((time * 100) % 100);

        timerText.text = minute.ToString("Timer: 00") + ":" +second.ToString("00") + "." +milli.ToString("00");

        if (besttime == Mathf.Infinity)
        {
            bestTimeText.text = "BEST: --:--.--";
        }
        else
        {
            int bestMinute = (int)(besttime / 60);
            int bestSecond = (int)(besttime % 60);
            int bestMilli = (int)((besttime * 100) % 100);

            bestTimeText.text = bestMinute.ToString("BEST: 00") + ":" +bestSecond.ToString("00") + "." +bestMilli.ToString("00");
        }
    }

    public void Lapfinish()
    {
        if (laptime < besttime)
        {
            besttime = laptime;
        }

        laptime = 0f;
    }

    public void StopTimer()
    {
        isRunning = false;
    }
}