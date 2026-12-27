using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCard : MonoBehaviour
{
    [SerializeField] private UpgradeCounterManager upgradeCounterManager;
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private UpgradeSO upgradeSO;

    [SerializeField] private int cardID;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Image icon;
    [SerializeField] private Image cardBackground;
    [SerializeField] private Button button;

    [SerializeField] private float moveSpeed;
    [SerializeField] private float coinSpawn;
    [SerializeField] private float clockSpawn;
    [SerializeField] private float countDown;
    [SerializeField] private float clockSeconds;
    [SerializeField] private float coinSeconds;
    [SerializeField] private float coinMoney;
    [SerializeField] private float clockMoney;
    [SerializeField] private float timeOnLastClock;
    [SerializeField] private float moneyOnLastChip;
    [SerializeField] private float clocksAtStart;
    [SerializeField] private float timeForChipsAtStart;
    [SerializeField] private float freeRerolls;

    [SerializeField] private float cost;

    private void Start()
    {
        upgradeCounterManager = FindObjectOfType<UpgradeCounterManager>();
        SpriteState spriteState = button.spriteState;
        spriteState.highlightedSprite = upgradeSO.selectedCardBackgrounds[upgradeSO.rarity[cardID]];
        spriteState.pressedSprite = upgradeSO.selectedCardBackgrounds[upgradeSO.rarity[cardID]];
        icon.sprite = upgradeSO.icons[cardID];
        cardBackground.sprite = upgradeSO.cardBackgrounds[upgradeSO.rarity[cardID]];
    }
    private void Update()
    {
        titleText.SetText(upgradeSO.names[cardID]);
        descriptionText.SetText(upgradeSO.descriptions[cardID]);
        costText.SetText("Cost: $" + upgradeSO.cost[cardID]);
    }
    public void SelectCard()
    {
        if (shopSO.money >= upgradeSO.cost[cardID])
        {
            shopSO.money -= upgradeSO.cost[cardID];
            if (upgradeCounterManager != null)
            {
                upgradeCounterManager.OnCountIncreased(cardID);
            }
            else
            {
                Debug.LogError("Upgrade counter manager could not be found by upgrade card!");
            }
                //upgradeSO.upgradeCount[cardID]++;

                shopSO.moveSpeed += moveSpeed;
            shopSO.coinSpawn += coinSpawn;
            shopSO.clockSpawn += clockSpawn;
            shopSO.countdown += countDown;
            shopSO.clockSeconds += clockSeconds;
            shopSO.coinSeconds += coinSeconds;
            shopSO.coinMoney += coinMoney;
            shopSO.clockMoney += clockMoney;
            shopSO.timeOnLastClock += timeOnLastClock;
            shopSO.moneyOnLastCoin += moneyOnLastChip;
            shopSO.clocksAtStart += clocksAtStart;
            shopSO.timeForChipsAtStart += timeForChipsAtStart;
            shopSO.freeRerolls += freeRerolls;


            Destroy(gameObject);
        }
    }
}
