using UnityEngine;
using TMPro;

public class RAP : MonoBehaviour
{
    public unzun player;
    public TMP_Text laptext;
    
    void Start()
    {
       
    }


    void Update()
    {
        int showLap = Mathf.Min(player.lap + 1, player.maxlap);

        laptext.text = "LAP " + showLap + "/" + player.maxlap;
    }
}
