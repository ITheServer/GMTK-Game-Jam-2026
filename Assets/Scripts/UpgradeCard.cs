using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeCard : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;

    [SerializeField] private int cardID;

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

    public void SelectCard()
    {
        if (shopSO.money >= cost)
        {
            shopSO.money -= cost;
            shopSO.upgradeCount[cardID]++;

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
