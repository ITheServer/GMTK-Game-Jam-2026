using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MoneyText : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float effectTimer;
    [SerializeField] private float effectLength;
    [SerializeField] private float effectStrength;

    void Update()
    {
        if (shopSO.moneyIncreased)
        {
            shopSO.moneyIncreased = false;
            effectTimer = effectLength / 2;

        }
        effectTimer += Time.deltaTime;
        float sizeIncrease = (effectLength / effectTimer) / 2 * effectStrength;
        transform.localScale = new Vector3(1 + sizeIncrease, 1 + sizeIncrease, 1);
        text.SetText("$" + Mathf.Round(shopSO.money).ToString());
    }
}
