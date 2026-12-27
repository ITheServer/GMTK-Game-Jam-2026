using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using UnityEngine;

public class UpgradeCardManager : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private UpgradeSO upgradeSO;
    [SerializeField] private CountdownSO countdownSO;

    [SerializeField] private GameObject nextStageButton;

    [SerializeField] private List<GameObject> commonCards;
    [SerializeField] private List<GameObject> uncommonCards;
    [SerializeField] private List<GameObject> rareCards;
    private List<GameObject> currentCommonCards = new List<GameObject>(3);
    private List<GameObject> currentUncommonCards = new List<GameObject>(3);
    private List<GameObject> currentRareCards = new List<GameObject>(3);

    [SerializeField] private CountDownController countDownController;
    [SerializeField] private MazeGenerator mazeGenerator;
    [SerializeField] private CollectableGenerator collectableGenerator;

    [SerializeField] private GameObject player;

    [SerializeField] private TextMeshProUGUI rerollPriceText;



    // Start is called before the first frame update
    void Start()
    {
        shopSO.rerollCost = 1;
        shopSO.rerollsUsed = 0;
        shopSO.inShop = false;
        upgradeSO.upgradeCount = new int[12];
        //0 = coffee, 1 = snooze, 2 = iteration, 3 = another time, 4 = clock speed, 5 = cache money
        //6 = overclock, 7 = lag, 8 = moore's law, 9 = golden hour, 10 = temporal distortion, 11 = recalculate
        shopSO.currentRound = 1;
        shopSO.money = 0;
        shopSO.moveSpeed = 0;
        shopSO.coinSpawn = 0;
        shopSO.clockSpawn = 0;
        shopSO.countdown = 0;
        shopSO.clockSeconds = 0;
        shopSO.coinSeconds = 0;
        shopSO.coinMoney = 0;
        shopSO.clockMoney = 0;
        shopSO.timeOnLastClock = 0;
        shopSO.moneyOnLastCoin = 0;


        shopSO.clocksCollected = 0;
        shopSO.coinsCollected = 0;
    }
    private void Update()
    {
        rerollPriceText.SetText("Reroll: $" + (shopSO.rerollCost - shopSO.freeRerolls));
        if (shopSO.freeRerolls > shopSO.rerollsUsed)
        {
            rerollPriceText.SetText("Reroll: Free");
        }
        if (shopSO.enterShop)
        {
            shopSO.enterShop = false;
            SpawnCards(3);
        }
    }

    public void SpawnCards(int number)
    {
        nextStageButton.SetActive(true);
        ResetCards();
        currentCommonCards.AddRange(commonCards);
        currentUncommonCards.AddRange(uncommonCards);
        currentRareCards.AddRange(rareCards);
        for (int i = 0; i < number; i++)
        {
            float chance = Random.Range(0f, 1f);
            if (chance < .6)//common
            {
                GameObject cardToSpawn = currentCommonCards[Random.Range(0, currentCommonCards.Count)];
                currentCommonCards.Remove(cardToSpawn);
                Instantiate(cardToSpawn, transform);
            }
            else if (chance < .9)//uncommon
            {
                GameObject cardToSpawn = currentUncommonCards[Random.Range(0, currentUncommonCards.Count)];
                currentUncommonCards.Remove(cardToSpawn);
                Instantiate(cardToSpawn, transform);
            }
            else
            {
                GameObject cardToSpawn = currentRareCards[Random.Range(0, currentRareCards.Count)];
                currentRareCards.Remove(cardToSpawn);
                Instantiate(cardToSpawn, transform);
            }
        }
    }
    public void NextStage()
    {
        shopSO.rerollCost = Mathf.RoundToInt(1 * countdownSO.countDownMultiplier);
        shopSO.rerollsUsed = 0;
        collectableGenerator.RemoveCollectables();
        ResetCards();
        countDownController.ResetCountDown();
        //countdown is started in maze generation script.
        StartCoroutine(mazeGenerator.StartGeneration());
        player.transform.position = new Vector2(0,0);
        shopSO.inShop = false;
        shopSO.clocksCollected = 0;
        shopSO.coinsCollected = 0;
    }
    public void Reroll()
    {
        if (shopSO.freeRerolls > shopSO.rerollsUsed)
        {
            ResetCards();
            SpawnCards(3);
            shopSO.rerollsUsed++;
            shopSO.rerollCost++;
        }
        else if (shopSO.money >= shopSO.rerollCost - shopSO.freeRerolls)
        {
            
            shopSO.money -= shopSO.rerollCost - shopSO.freeRerolls; 
            ResetCards();
            SpawnCards(3);
            shopSO.rerollsUsed++;
            shopSO.rerollCost++;
        }
    }
    public void ResetCards()
    {
        for (int i = 0; i < transform.childCount; i++)//destroys all previous upgrade cards.
        {
            Destroy(transform.GetChild(i).gameObject);
        }
        currentCommonCards.Clear();
        currentUncommonCards.Clear();
        currentRareCards.Clear();
    }
}
