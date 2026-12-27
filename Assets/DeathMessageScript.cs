using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeathMessageScript : MonoBehaviour
{
    [SerializeField] private List<string> deathMessages;
    [SerializeField] private TextMeshProUGUI text;
    void Start()
    {
        text.SetText(deathMessages[Random.Range(0, deathMessages.Count)]);
    }

    void Update()
    {
        
    }
}
