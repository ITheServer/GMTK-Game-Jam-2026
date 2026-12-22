using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeSO", menuName = "UpgradeSO")]

public class UpgradeSO : ScriptableObject
{
    public int[] upgradeCount;
    public List<string> names;
    public List<string> descriptions;
    public List<int> rarity;
    public List<int> cost;
    public List<Sprite> icons;
    public List<Sprite> cardBackgrounds;
    public List<Sprite> selectedCardBackgrounds;

}
