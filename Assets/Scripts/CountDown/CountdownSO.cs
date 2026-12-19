using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CountdownSO", menuName = "CountdownSO")]
public class CountdownSO : ScriptableObject
{
    public float currentCountDownTime;
    public float baseCountDownTime;
    public bool countDownOn;
    public bool playerDead;
    public float countDownMultiplier;
    public bool timeIncreased;

}
