using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    public AudioMixer mixer;   // MainMixer from Menna
    public Slider master, ambient, sfx, flame;

    void Start()
    {
        // The text is the name of the volume knob inside the mixer.
        SetupSlider(master, "MasterVol");
        SetupSlider(ambient, "AmbientVol");
        SetupSlider(sfx, "SFXVol");
        SetupSlider(flame, "FlameVol");
    }

    void SetupSlider(Slider slider, string parameterName)
    {
        // Load what the player chose last time (0.8 the very first time).
        float saved = PlayerPrefs.GetFloat(parameterName, 0.8f);

        // Show it on the slider without triggering the change event.
        slider.SetValueWithoutNotify(saved);
        ApplyVolume(parameterName, saved);

        // From now on, every time the slider moves: apply it and remember it.
        slider.onValueChanged.AddListener(value =>
        {
            ApplyVolume(parameterName, value);
            PlayerPrefs.SetFloat(parameterName, value);
        });
    }

    void ApplyVolume(string parameterName, float value)
    {
        if (mixer == null)
            return;   // no mixer yet, nothing to change

        // Sliders are 0 to 1, but the mixer wants decibels.
        // We avoid 0 because log of 0 does not exist (it would be silent forever).
        float safeValue = Mathf.Clamp(value, 0.0001f, 1f);
        float decibels = Mathf.Log10(safeValue) * 20f;

        mixer.SetFloat(parameterName, decibels);
    }
}