using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CountDownText : MonoBehaviour
{
    [SerializeField] private CountdownSO countdownSO;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float effectTimer;
    [SerializeField] private float effectLength;
    [SerializeField] private float effectStrength;

    void Update()
    {
        if (countdownSO.timeIncreased)
        {
            countdownSO.timeIncreased = false;
            effectTimer = effectLength / 2;
        }
        effectTimer += Time.deltaTime;
        float sizeIncrease = (effectLength / effectTimer) / 2 * effectStrength;
        transform.localScale = new Vector3(1 + sizeIncrease, 1 + sizeIncrease, 1);
        text.SetText((Mathf.Round(countdownSO.currentCountDownTime * 10) * 0.1).ToString());//code to round to 1 decimal place
    }
}
