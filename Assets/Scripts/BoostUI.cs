using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BoostUI : MonoBehaviour
{
    public unzun player;
    public Slider boostBar;
    public TMP_Text readyText;

    void Update()
    {
        boostBar.value = Mathf.Clamp(player.boostGauge+player.driftGauge,0f,100f);

        if (player.boostReady)
        {
            readyText.gameObject.SetActive(true);
            readyText.text = "BOOST ZUN BI DAM!";
        }
        else
        {
            readyText.gameObject.SetActive(false);
        }
    }
}