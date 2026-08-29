using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingButton : MonoBehaviour
{
    private Button _setting;
    [SerializeField] private GameObject _settingPrefab;
    [SerializeField] private GameObject soundPrefab;
    void Start()
    {
        _setting = GetComponent<Button>();
        _setting.onClick.AddListener(Movement);

    }

    private void Movement()
    {
        Instantiate(soundPrefab);
        _settingPrefab.SetActive(true);
    }
}
