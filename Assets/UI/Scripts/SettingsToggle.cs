using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class SettingsToggle : MonoBehaviour
{
    public enum SettingType
    {
        Music,
        Sound,
        Vibration
    }

    [SerializeField] private SettingType setting;

    private Toggle toggle;
    private string Key => "Settings." + setting;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        toggle.SetIsOnWithoutNotify(
            PlayerPrefs.GetInt(Key, 1) == 1
        );

        toggle.onValueChanged.AddListener(SaveSetting);
    }

    private void OnDisable()
    {
        toggle.onValueChanged.RemoveListener(SaveSetting);
    }

    private void SaveSetting(bool value)
{
    PlayerPrefs.SetInt(Key, value ? 1 : 0);
    PlayerPrefs.Save();

    if (AudioManager.Instance != null)
    {
        AudioManager.Instance.ApplySettings();
        AudioManager.Instance.PlayClick();
    }
}
}