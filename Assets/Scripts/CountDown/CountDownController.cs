using System.Collections;
using System.Collections.Generic;
using Microsoft.Win32.SafeHandles;
using UnityEngine;

public class CountDownController : MonoBehaviour
{
    [SerializeField] private CountdownSO countdownSO;
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private GameObject deathScreen;
    // Update is called once per frame
    private void Start()
    {
        countdownSO.countDownMultiplier = 0;
        countdownSO.playerDead = false;
        countdownSO.countDownMultiplier = 1;
        shopSO.isPaused = false;
        countdownSO.currentCountDownTime = countdownSO.baseCountDownTime;
        countdownSO.countDownOn = false;

    }
    void Update()
    {
        if (countdownSO.countDownOn && !shopSO.isPaused)//default mode, timer
        {
            
            countdownSO.currentCountDownTime -= Time.deltaTime * countdownSO.countDownMultiplier;//20% scaling per round
        }
        if (countdownSO.currentCountDownTime < 0)//player death
        {
            countdownSO.playerDead = true;
            countdownSO.countDownOn = false;
            countdownSO.currentCountDownTime = 0;
            deathScreen.SetActive(true);
        }

    }
    public void StartCountDown()
    {
        countdownSO.countDownOn = true;
    }
    public void ResetCountDown()//leaving shops, start game
    {
        countdownSO.currentCountDownTime = countdownSO.baseCountDownTime + shopSO.countdown;
        //countdownSO.countDownMultiplier *= (1.05f + shopSO.currentRound / 100f);
        countdownSO.countDownMultiplier *= 1.15f;

        countdownSO.currentCountDownTime += (shopSO.clockSeconds + 3) * shopSO.clocksAtStart;
        countdownSO.currentCountDownTime += (shopSO.coinSpawn + 5) * shopSO.timeForChipsAtStart;
    }
}
