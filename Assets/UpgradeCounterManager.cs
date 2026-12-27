using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeCounterManager : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private UpgradeSO upgradeSO;
    [SerializeField] private GameObject upgradeCounter;
    [SerializeField] private GameObject upgradeCounterTooltip;
    [SerializeField] private GameObject tooltipParent;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnCountIncreased(int purchasedUpgradeID)//called whenever an upgrade card is clicked
    { 
        if (upgradeSO.upgradeCount[purchasedUpgradeID] == 0)//first time upgrade is selected, 
        {
            GameObject spawnedCounter = Instantiate(upgradeCounter, transform);
            UpgradeCounter upgradeCounterScript = spawnedCounter.GetComponent<UpgradeCounter>();
            upgradeCounterScript.upgradeID = purchasedUpgradeID;
            GameObject spawnedTooltip = Instantiate(upgradeCounterTooltip, tooltipParent.transform);
            UpgradeCounterTooltip tooltipScript = spawnedTooltip.GetComponent<UpgradeCounterTooltip>();
            tooltipScript.upgradeID = purchasedUpgradeID;
        }
        upgradeSO.upgradeCount[purchasedUpgradeID]++;
    }
}
