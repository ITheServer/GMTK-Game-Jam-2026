using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCounter : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private UpgradeSO upgradeSO;
    public int upgradeID;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private TextMeshProUGUI countTextBG;

    [SerializeField] private Image icon;
    [SerializeField] private Image cardBackground;
    //[SerializeField] private GameObject counters;
    //[SerializeField] private TextMeshProUGUI[] counterText;


    private void Start()
    {
        icon.sprite = upgradeSO.icons[upgradeID];
        //cardBackground.sprite = upgradeSO.cardBackgrounds[upgradeSO.rarity[upgradeID]];
    }
    void Update()
    {
        //titleText.SetText(upgradeSO.names[upgradeID]);
        descriptionText.SetText(upgradeSO.names[upgradeID] +"<br><br>"+ upgradeSO.descriptions[upgradeID]);
        //costText.SetText("Cost: $" + upgradeSO.cost[upgradeID]);
        countText.SetText("x"+ upgradeSO.upgradeCount[upgradeID]);
        countTextBG.SetText("x" + upgradeSO.upgradeCount[upgradeID]);


        /*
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
        */

    }
}
