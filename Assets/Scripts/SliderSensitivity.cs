using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;


public class SliderSensitivity : MonoBehaviour
{

    [SerializeField] private Slider sliders;
    [SerializeField] private TextMeshProUGUI sense;
    private float _sensi;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _sensi = PlayerPrefs.GetFloat("sensitivity", _sensi);
        sliders.value = _sensi;
        _sensi = Mathf.Clamp(_sensi, 0f, 5f);
        sense.text = _sensi.ToString("F2");
        sliders.onValueChanged.AddListener(OnSliderChanged);
        OnSliderChanged(sliders.value);
    }

    // Update is called once per frame

    private void OnSliderChanged(float value)
    {
        sense.text =value.ToString("F2");
        SetSensitivity(value);
    }
    public void SetSensitivity(float _sensii)

    {
        PlayerPrefs.SetFloat("sensitivity", _sensii);
        PlayerPrefs.Save();
    }
}
