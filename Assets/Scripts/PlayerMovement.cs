using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CountdownSO countdownSO;
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private float basePlayerSpeed;
    [SerializeField] private bool tutorial;
    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private float timeBetweenFrames;
    [SerializeField] private float currentFrameTime;
    [SerializeField] private int currentFrame;

    [SerializeField] private SpriteRenderer sr;

    [SerializeField] private int currentAnimationID;

    [SerializeField] private Sprite[] stillAnimation;
    [SerializeField] private Sprite[] downWalkAnimation;
    [SerializeField] private Sprite[] upWalkAnimation;
    [SerializeField] private Sprite[] leftWalkAnimation;
    [SerializeField] private Sprite[] rightWalkAnimation;

    [SerializeField] private GameObject Explosion;

    [SerializeField] private CameraShakeScript cameraShakeScript;
    [SerializeField] private bool playedDeathAnimation;
 
    private void Start()
    {
        playedDeathAnimation = false;
        shopSO.inShop = false;
        shopSO.moveSpeed = 0;
        sr.color = Color.white;
        countdownSO.playerDead = false;
    }
    void Update()
    {
        if (countdownSO.playerDead && !playedDeathAnimation)
        {
            sr.color = Color.clear;
            cameraShakeScript.StartScreenShake(0.2f);
            Explosion.SetActive(true);
            playedDeathAnimation = true;

        }

        currentFrameTime -= Time.deltaTime;
        if (currentFrameTime < 0)
        {
            currentFrame++;
            if (currentFrame > 3)
            {
                currentFrame = 0;
            }
            sr.sprite = GetCurrentSprite(currentAnimationID);
            currentFrameTime = timeBetweenFrames;
        }

        if ((!countdownSO.playerDead && !shopSO.inShop && countdownSO.countDownOn && !shopSO.isPaused) || tutorial)
        {
            Vector2 moveDirection = new Vector2(0, 0);
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                currentAnimationID = 2;
                sr.sprite = GetCurrentSprite(currentAnimationID);
                moveDirection = new Vector2(moveDirection.x, 1);
            }
            else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                currentAnimationID = 1;
                sr.sprite = GetCurrentSprite(currentAnimationID);
                moveDirection = new Vector2(moveDirection.x, -1);
            }
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                currentAnimationID = 4;
                sr.sprite = GetCurrentSprite(currentAnimationID);
                moveDirection = new Vector2(-1, moveDirection.y);
            }
            else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                currentAnimationID = 3;
                sr.sprite = GetCurrentSprite(currentAnimationID);
                moveDirection = new Vector2(1, moveDirection.y);
            }
            else
            {
                currentAnimationID = 0;
            }
            rb.AddForce(basePlayerSpeed * (shopSO.moveSpeed + 1) * Time.deltaTime * moveDirection.normalized, ForceMode2D.Impulse);
        }
    }
    private Sprite GetCurrentSprite(int currentAnimationID)
    {
        return currentAnimationID switch
        {
            0 => stillAnimation[currentFrame],
            1 => downWalkAnimation[currentFrame],
            2 => upWalkAnimation[currentFrame],
            3 => leftWalkAnimation[currentFrame],
            4 => rightWalkAnimation[currentFrame],
            _ => stillAnimation[currentFrame]
        };
    }
    public void PauseMenu()
    {
        shopSO.isPaused = !shopSO.isPaused;
    }
}
