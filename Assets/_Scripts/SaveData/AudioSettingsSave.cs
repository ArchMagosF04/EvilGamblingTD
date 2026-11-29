using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsSave : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundSlider;

    private void Awake()
    {
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        soundSlider.onValueChanged.AddListener(SetSoundVolume);
    }

    private void Start()
    {
        musicSlider.value = PlayerPrefs.GetFloat("SavedMusicVolume", 1);
        soundSlider.value = PlayerPrefs.GetFloat("SavedSoundVolume", 1);
    }

    private void OnDisable()
    {
        musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        soundSlider.onValueChanged.RemoveListener(SetSoundVolume);
    }

    public void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat("SavedMusicVolume", volume);
    }

    public void SetSoundVolume(float volume)
    {
        PlayerPrefs.SetFloat("SavedSoundVolume", volume);
    }
}
