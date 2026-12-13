using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CountdownSO countdownSO;
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private float basePlayerSpeed;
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
    // Update is called once per frame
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

        if (!countdownSO.playerDead && !shopSO.inShop)
        {
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                currentAnimationID = 2;
                sr.sprite = GetCurrentSprite(currentAnimationID);
                rb.AddForce(basePlayerSpeed * (shopSO.moveSpeed + 1) * Time.deltaTime * Vector2.up, ForceMode2D.Impulse);
            }
            else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                currentAnimationID = 4;
                sr.sprite = GetCurrentSprite(currentAnimationID);
                rb.AddForce(basePlayerSpeed * (shopSO.moveSpeed + 1) * Time.deltaTime * Vector2.left, ForceMode2D.Impulse);
            }
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                currentAnimationID = 1;
                sr.sprite = GetCurrentSprite(currentAnimationID);
                rb.AddForce(basePlayerSpeed * (shopSO.moveSpeed + 1) * Time.deltaTime * Vector2.down, ForceMode2D.Impulse);
            }
            else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                currentAnimationID = 3;
                sr.sprite = GetCurrentSprite(currentAnimationID);
                rb.AddForce(basePlayerSpeed * (shopSO.moveSpeed + 1) * Time.deltaTime * Vector2.right, ForceMode2D.Impulse);
            }
            else
            {
                currentAnimationID = 0;
            }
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
