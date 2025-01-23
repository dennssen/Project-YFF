using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SliderController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI sliderValueText;
    public void SetSliderValue(float value)
    {
        float precentage = value * 100;
        if (precentage < 0.15)
        {
            precentage = 0;
        }
        sliderValueText.text = $"{precentage.ToString("0.0")}%";
    }
}
