using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MoneyText : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float colourTimer;

    void Update()
    {
        text.SetText("$" + Mathf.Round(shopSO.money).ToString());
        if (shopSO.moneyIncreased)
        {
            shopSO.moneyIncreased = false;
            //colourTimer = 1;
        }
        //if (colourTimer > 0)
        //{
            //text.fontSize = 19 - colourTimer;
        //    colourTimer -= Time.deltaTime;
        //}
    }
}
