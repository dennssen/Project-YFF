using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TextController : MonoBehaviour
{
    public string startText;
    [Header("Target")]
    public Component targetComponent;
    public string targetVariableName;
    [Space]
    public string endText;
    private TextMeshProUGUI textMeshProText;

    private System.Reflection.FieldInfo fieldInfo;
    // Start is called before the first frame update
    void Start()
    {
        textMeshProText = GetComponent<TextMeshProUGUI>();
        if (targetComponent != null && !string.IsNullOrEmpty(targetVariableName))
        {
            fieldInfo = targetComponent.GetType().GetField(targetVariableName);
        }
    }

    // Update is called once per frame
    void Update()
    {
        string midText = null;
        if (fieldInfo != null && targetComponent != null)
        {
            var value = fieldInfo.GetValue(targetComponent);
            if (value.GetType() == typeof(string))
            {
                midText = (string)value;
            }
            else
            {
                midText = value?.ToString();
            }
        }
        else return;

        if (midText == null)
        {
            return;
        }

        string text = "";

        if (!string.IsNullOrEmpty(startText))
        {
            text += startText;
        }

        text += midText;

        if (!string.IsNullOrEmpty(endText))
        {
            text += endText;
        }

        textMeshProText.text = text;
    }
}
