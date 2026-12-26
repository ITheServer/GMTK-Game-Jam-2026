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
    //[SerializeField] private bool highScore;
    // Update is called once per frame
    void Update()
    {
        if (shopSO.inShop)//shows current stat and stat next round
        {
            if (showRound)
            {
                text.SetText("Floor " + (shopSO.currentRound - 1) + " -> " + shopSO.currentRound);
            }
            else
            {
                text.SetText("Time Mult: x" + Mathf.Round(countdownSO.countDownMultiplier * 10f) * 0.1f + " -> x" + Mathf.Round(countdownSO.countDownMultiplier * 1.15f * 10f) * 0.1f);
            }
        }
        else//shows only current stat
        {
            if (showRound)
            {
                text.SetText("Floor " + shopSO.currentRound);
            }
            else
            {
                text.SetText("Time Mult: x" + Mathf.Round(countdownSO.countDownMultiplier * 10f) * 0.1f);
            }
        }
    }
}
