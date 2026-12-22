
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsPercentageDisplay : MonoBehaviour
{
    void Start()
    {
        Setup("MasterVolumeSlider", "MasterVolumePercent");
        Setup("MusicVolumeSlider", "MusicVolumePercent");
        Setup("SFXVolumeSlider", "SFXVolumePercent");
    }

    void Setup(string sliderName, string textName)
    {
        Transform panel = transform.Find("SettingsPanel");

        if (panel == null)
        {
            Debug.LogWarning("SettingsPanel not found!");
            return;
        }

        Transform sliderObject = panel.Find(sliderName);
        Transform textObject = panel.Find(textName);

        if (sliderObject == null || textObject == null)
        {
            Debug.LogWarning("Missing: " + sliderName +
                             " or " + textName);
            return;
        }

        Slider slider = sliderObject.GetComponent<Slider>();
        TextMeshProUGUI label =
            textObject.GetComponent<TextMeshProUGUI>();

        if (slider == null || label == null)
            return;

        // Set the percentage when the menu loads.
        UpdatePercentage(slider.value, label);

        // Update whenever the slider moves.
        slider.onValueChanged.AddListener(
            value => UpdatePercentage(value, label));
    }

    void UpdatePercentage(float value, TextMeshProUGUI label)
    {
        int percent = Mathf.RoundToInt(value * 100f);
        label.text = percent + "%";
    }
}

