using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UpgradeCounter : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private GameObject[] counters;
    [SerializeField] private TextMeshProUGUI[] counterText;


    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < counters.Length; i++)
        {
            if (shopSO.upgradeCount[i] > 0)//makes sure upgrade doesn't show up before picked.
            {
                counters[i].SetActive(true);
                counterText[i].SetText("x" + shopSO.upgradeCount[i]);
            }
            else
            {
                counters[i].SetActive(false);
            }
        }
    }
}
