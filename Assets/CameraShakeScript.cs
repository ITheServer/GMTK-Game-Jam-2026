using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class CameraShakeScript : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private AnimationCurve screenShakeCurve;
    [SerializeField] private Vector3 startPosition;
    // Start is called before the first frame update
    void Start()
    {
        startPosition = transform.position;
    }
    public void StartScreenShake(float duration)
    {
        if (shopSO.screenShake)//screenshake toggled in settings
        {
            StartCoroutine(CameraShake(duration));
        }
    }
     public IEnumerator CameraShake(float duration)
    {
        float timeElapsed = 0;
        float strength;
        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            strength = screenShakeCurve.Evaluate(timeElapsed / duration);
            Vector3 direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
            direction *= strength;
            transform.position = startPosition + direction;
            yield return null;
        }
        transform.position = startPosition;
     }
}
