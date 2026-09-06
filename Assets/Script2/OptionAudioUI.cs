using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class OptionAudioUI : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("BGM")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private TextMeshProUGUI bgmValueText;

    [Header("SE")]
    [SerializeField] private Slider seSlider;
    [SerializeField] private TextMeshProUGUI seValueText;


    private const string BGM_KEY = "BGMVolume01";
    private const string SE_KEY = "SEVolume01";


    // =========================================
    // OPTIONパネルが表示されるたびに呼ばれる
    // =========================================
    private void OnEnable()
    {
        // まず古いイベントを削除
        // 二重登録防止
        if (bgmSlider != null)
        {
            bgmSlider.onValueChanged.RemoveListener(SetBGMVolume);
        }

        if (seSlider != null)
        {
            seSlider.onValueChanged.RemoveListener(SetSEVolume);
        }


        // =====================================
        // 保存した音量を読み込む
        // =====================================

        float bgmVolume =
            PlayerPrefs.GetFloat(BGM_KEY, 1f);

        float seVolume =
            PlayerPrefs.GetFloat(SE_KEY, 1f);


        Debug.Log("BGM読み込み = " + bgmVolume);
        Debug.Log("SE読み込み = " + seVolume);


        // =====================================
        // Sliderへ反映
        // =====================================

        if (bgmSlider != null)
        {
            bgmSlider.SetValueWithoutNotify(bgmVolume);
        }

        if (seSlider != null)
        {
            seSlider.SetValueWithoutNotify(seVolume);
        }


        // =====================================
        // 数字と実際の音量へ反映
        // =====================================

        ApplyBGMVolume(bgmVolume);
        ApplySEVolume(seVolume);


        // =====================================
        // 最後にイベント登録
        // =====================================

        if (bgmSlider != null)
        {
            bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        }

        if (seSlider != null)
        {
            seSlider.onValueChanged.AddListener(SetSEVolume);
        }
    }


    // =========================================
    // パネルが閉じた
    // =========================================
    private void OnDisable()
    {
        // イベント解除
        if (bgmSlider != null)
        {
            bgmSlider.onValueChanged.RemoveListener(SetBGMVolume);
        }

        if (seSlider != null)
        {
            seSlider.onValueChanged.RemoveListener(SetSEVolume);
        }
    }


    // =========================================
    // BGM Slider
    // =========================================
    public void SetBGMVolume(float value)
    {
        value = Mathf.Clamp01(value);


        Debug.Log("BGM Slider変更 = " + value);


        ApplyBGMVolume(value);


        PlayerPrefs.SetFloat(
            BGM_KEY,
            value
        );

        PlayerPrefs.Save();
    }


    // =========================================
    // SE Slider
    // =========================================
    public void SetSEVolume(float value)
    {
        value = Mathf.Clamp01(value);


        Debug.Log("SE Slider変更 = " + value);


        ApplySEVolume(value);


        PlayerPrefs.SetFloat(
            SE_KEY,
            value
        );

        PlayerPrefs.Save();
    }


    // =========================================
    // BGMを反映
    // =========================================
    private void ApplyBGMVolume(float value)
    {
        SetMixerVolume(
            "BGMVolume",
            value
        );


        if (bgmValueText != null)
        {
            bgmValueText.text =
                Mathf.RoundToInt(
                    value * 100f
                ).ToString();
        }
    }


    // =========================================
    // SEを反映
    // =========================================
    private void ApplySEVolume(float value)
    {
        SetMixerVolume(
            "SEVolume",
            value
        );


        if (seValueText != null)
        {
            seValueText.text =
                Mathf.RoundToInt(
                    value * 100f
                ).ToString();
        }
    }


    // =========================================
    // 0～1 → dB
    // =========================================
    private void SetMixerVolume(
        string parameterName,
        float value)
    {
        value = Mathf.Clamp01(value);


        if (value <= 0.001f)
        {
            audioMixer.SetFloat(
                parameterName,
                -80f
            );

            return;
        }


        float db =
            Mathf.Log10(value) * 20f;


        audioMixer.SetFloat(
            parameterName,
            db
        );
    }
}