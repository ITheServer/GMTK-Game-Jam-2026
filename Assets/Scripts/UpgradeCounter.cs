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
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private TextMeshProUGUI countTextBG;

    [SerializeField] private Image icon;


    private void Start()
    {
        icon.sprite = upgradeSO.icons[upgradeID];

    }
    void Update()
    {
        countText.SetText("x"+ upgradeSO.upgradeCount[upgradeID]);
        countTextBG.SetText("x" + upgradeSO.upgradeCount[upgradeID]);
       
    }
}
