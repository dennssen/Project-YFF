using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class SliderController : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI sliderValueText;
    [SerializeField] private string valueformat = "0";
    [SerializeField] private string startText = string.Empty;
    [SerializeField] private string endText = string.Empty;
    [SerializeField] private bool percentage = false;
    [Space]
    [SerializeField] private string maxText = string.Empty;
    [SerializeField] private string minText = string.Empty;

    private void Start()
    {
        SetSliderValue(slider.value);
        slider.onValueChanged.AddListener((float value) => { SetSliderValue(slider.value); });
    }

    public void SetSliderValue(float value)
    {
        if (percentage)
        {
            value = value * 100;
        }

        if (value >= slider.maxValue - 0.1 && !string.IsNullOrEmpty(maxText))
        {
            sliderValueText.text = $"{startText} {maxText}{(percentage ? "%" : "")} {endText}";
        }
        else if (value <= slider.minValue + 0.1 && !string.IsNullOrEmpty(minText))
        {
            sliderValueText.text = $"{startText} {minText}{(percentage ? "%" : "")} {endText}";
        }
        else
        {
            sliderValueText.text = $"{startText} {value.ToString(valueformat)}{(percentage ? "%" : "")} {endText}";
        }
    }
}
