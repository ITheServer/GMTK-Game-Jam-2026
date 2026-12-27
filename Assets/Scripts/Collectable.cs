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

            if (collectableID == 0)//microchip
            {
                cameraShakeScript.StartScreenShake(0.05f);
                shopSO.coinsCollected++;
                shopSO.money += moneyIncrease + shopSO.coinMoney;
                if (shopSO.coinSeconds > 0)
                {
                    countdownSO.currentCountDownTime += shopSO.coinSeconds;
                    countdownSO.timeIncreased = true;
                }
                shopSO.moneyIncreased = true;
                if (shopSO.coinsCollected == shopSO.coinSpawn + 5)//collected last microchip
                {
                    shopSO.money += shopSO.moneyOnLastCoin;
                }

            }
            if (collectableID == 1)//bonus clock
            {
                cameraShakeScript.StartScreenShake(0.05f);
                shopSO.clocksCollected++;
                countdownSO.currentCountDownTime += timeIncrease + shopSO.clockSeconds;
                countdownSO.timeIncreased = true;
                if (shopSO.clocksCollected == shopSO.clockSpawn + 5)//collected last clock
                {
                    Debug.Log("Overtime");
                    countdownSO.currentCountDownTime += shopSO.timeOnLastClock;
                }
            }
            if (collectParticles != null)
            {
                Instantiate(collectParticles, transform.position, Quaternion.identity);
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
