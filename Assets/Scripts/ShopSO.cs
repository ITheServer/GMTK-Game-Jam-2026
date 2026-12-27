using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShopSO", menuName = "ShopSO")]
public class ShopSO : ScriptableObject
{
    public float money;

    public bool enterShop;
    public bool inShop;
    public bool isPaused;

    public bool screenShake;

    public int rerollCost;
    public int rerollsUsed;

    public int currentRound;

    public float moveSpeed;
    public float coinSpawn;
    public float clockSpawn;
    public float countdown;
    public float clockSeconds;
    public float coinSeconds;
    public float clockMoney;
    public float coinMoney;
    public float timeOnLastClock;
    public float moneyOnLastCoin;
    public float clocksAtStart;
    public float timeForChipsAtStart;
    public float freeRerolls;

    public Vector3 exitPos;

    //public int[] upgradeCount;
    public bool moneyIncreased;

    public int clocksCollected;
    public int coinsCollected;


}
