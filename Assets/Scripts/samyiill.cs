using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class samyiill : MonoBehaviour
{
    public TMP_Text countText;

    public static bool canMove = false;

    public GameObject finishzz;
    public void finish()
    {
        finishzz.SetActive(true);
        FindFirstObjectByType<Timer>().StopTimer();
    }
    void Start()
    {
        StartCoroutine(CountDown());
    }

    IEnumerator CountDown()
    {
        canMove = false;
        countText.color = Color.red;
        countText.text = "sam";
        yield return new WaitForSeconds(1f);

        countText.color = Color.orange;
        countText.text = "yee";
        yield return new WaitForSeconds(1f);

        countText.color = Color.yellow;
        countText.text = "ill";
        yield return new WaitForSeconds(1f);

        countText.color = Color.green;
        countText.text = "chull bal!";
        canMove = true;
        yield return new WaitForSeconds(1f);

        countText.text = "";
    }
}