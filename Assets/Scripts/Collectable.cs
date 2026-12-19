using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Collectable : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private CountdownSO countdownSO;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float moneyIncrease;
    [SerializeField] private float timeIncrease;
    [SerializeField] private bool Exit;
    [SerializeField] private GameObject collectParticles;
    [SerializeField] private SceneChangeScript sceneChangeScript;
    [SerializeField] private int collectableID;
    [SerializeField] private CameraShakeScript cameraShakeScript;

    private void Start()
    {
        cameraShakeScript = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CameraShakeScript>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            cameraShakeScript.StartScreenShake(0.1f);

            if (collectableID == 0)//microchip
            {
                shopSO.coinsCollected++;
            }
            if (collectableID == 1)//bonus clock
            {
                shopSO.clocksCollected++;
            }
            if (shopSO.clocksCollected == shopSO.clockSpawn + 5 && collectableID == 1)//collected last clock
            {
                countdownSO.currentCountDownTime += shopSO.timeOnLastClock;
            }
            if (shopSO.coinsCollected == shopSO.coinSpawn + 5 && collectableID == 0)//collected last microchip
            {
                shopSO.money += shopSO.moneyOnLastCoin;
            }
            if (collectParticles != null)
            {
                Instantiate(collectParticles, transform.position, Quaternion.identity);
            }
            if (moneyIncrease > 0)
            {
                shopSO.money += moneyIncrease + shopSO.coinMoney;
                if (shopSO.coinSeconds > 0)
                {
                    countdownSO.currentCountDownTime += shopSO.coinSeconds;
                    countdownSO.timeIncreased = true;
                }
                
                shopSO.moneyIncreased = true;
            }
            if (timeIncrease > 0)
            {
                countdownSO.currentCountDownTime += timeIncrease + shopSO.clockSeconds;
                if (shopSO.money > 0)
                {
                    shopSO.money += shopSO.clockMoney;
                    shopSO.moneyIncreased = true;
                }
                countdownSO.timeIncreased = true;
            }
            if (Exit)
            {
                if (cameraShakeScript != null)
                {
                    cameraShakeScript.StartScreenShake(0.1f);
                }
                if (sceneChangeScript != null)//used for main menu exit
                {
                    sceneChangeScript.ChangeScene(0.01f);
                }
                else
                {
                    countdownSO.currentCountDownTime = countdownSO.baseCountDownTime;
                    countdownSO.countDownOn = false;
                    shopSO.enterShop = true;
                    shopSO.currentRound++;
                    shopSO.inShop = true;
                }
                
                Debug.Log("Reached Exit!");
            }
            Destroy(gameObject);
        }
    }
       

}
