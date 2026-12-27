using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MutliplerAndRoundText : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private CountdownSO countdownSO;

    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private bool showRound;
    [SerializeField] private bool highScore;
    // Update is called once per frame
    void Update()
    {
        if (highScore)
        {
            text.SetText("Score: Floor " + shopSO.currentRound);
        }
        else if (showRound)
        {
            text.SetText("Floor " + (shopSO.currentRound - 1) + " -> " + shopSO.currentRound);
        }
        else
        {
            //text.SetText("Countdown Speed x" + Mathf.Round(countdownSO.countDownMultiplier * 10f) * 0.1f + " -> x" + Mathf.Round((countdownSO.countDownMultiplier * (1.05f + shopSO.currentRound / 100f)) * 10f) * 0.1f);
            text.SetText("Countdown Speed x" + Mathf.Round(countdownSO.countDownMultiplier * 10f) * 0.1f + " -> x" + Mathf.Round(countdownSO.countDownMultiplier * 1.15f * 10f) * 0.1f);

        }
    }
}
