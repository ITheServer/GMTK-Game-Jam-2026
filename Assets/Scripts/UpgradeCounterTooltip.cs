using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCounterTooltip : MonoBehaviour
{

    public int upgradeID;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private UpgradeSO upgradeSO;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private List<Sprite> cardSprites;
    // Start is called before the first frame update
    void Start()
    {
        backgroundImage.sprite = cardSprites[upgradeSO.rarity[upgradeID]];
    }
    private void Update()
    {
        descriptionText.SetText(upgradeSO.names[upgradeID] +"<br><br>"+ upgradeSO.descriptions[upgradeID]);
    }
}
