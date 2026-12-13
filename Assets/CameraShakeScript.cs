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
        if (shopSO.screenShake)
        {
            StartCoroutine(CameraShake(duration));
        }
    }
     public IEnumerator CameraShake(float duration)
    {
        if (shopSO.screenShake)
        {
            float timeElapsed = 0;
            float strength;
            while (timeElapsed < duration)
            {
                timeElapsed += Time.deltaTime;
                strength = screenShakeCurve.Evaluate(timeElapsed / duration);
                transform.position = startPosition + (Random.insideUnitSphere.normalized * strength);
                yield return null;
            }
            transform.position = startPosition;
        }
    }
}
