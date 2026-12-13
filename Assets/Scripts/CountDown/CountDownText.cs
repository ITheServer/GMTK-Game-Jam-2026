using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CountDownText : MonoBehaviour
{
    [SerializeField] private CountdownSO countdownSO;
    [SerializeField] private TextMeshProUGUI text;

    // Update is called once per frame
    void Update()
    {
        text.SetText((Mathf.Round(countdownSO.currentCountDownTime * 10) * 0.1).ToString());//code to round to 1 decimal place
    }
}
