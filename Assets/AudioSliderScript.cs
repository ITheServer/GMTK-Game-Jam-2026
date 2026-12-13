using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Audio;


public class AudioSliderScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ValueText;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private int sliderType;
    public void OnChangeSlider(float Value)
    {
        ValueText.SetText(Value.ToString());
        if (sliderType == 1)
        {
            audioMixer.SetFloat("Music Volume", Mathf.Log10(Value / 100) * 20);
        }
        else if (sliderType == 2)
        {
            audioMixer.SetFloat("SFX Volume", Mathf.Log10(Value / 100) * 20);
        }
    }
}
