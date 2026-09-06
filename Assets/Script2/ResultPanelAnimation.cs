using System.Collections;
using TMPro;
using UnityEngine;

public class ResultPanelAnimation : MonoBehaviour
{
    [Header("パネル")]
    [SerializeField] private RectTransform panel;

    [Header("表示するスコア / タイム")]
    [SerializeField] private TextMeshProUGUI mainText;


    [Header("登場アニメーション")]

    // 最初の大きさ
    [SerializeField] private float startScale = 0.2f;

    // 一度ちょっと大きくなる
    [SerializeField] private float overshootScale = 1.1f;

    // 最初の回転角度
    [SerializeField] private float startRotation = -180f;

    // 大きくなりながら回転する時間
    [SerializeField] private float growTime = 0.35f;

    // 1.1 → 1.0 に戻る時間
    [SerializeField] private float settleTime = 0.12f;


    [Header("カウントアップ")]
    [SerializeField] private float countUpDuration = 0.7f;

    // パネルが出てからカウント開始まで
    [SerializeField] private float countUpDelay = 0.15f;

    [Header("NEW RECORD")]
    [SerializeField] private GameObject newRecordObject;

    [Header("SE")]
    [SerializeField] private AudioSource audioSource;

    // カウントアップ中に鳴らす音
    [SerializeField] private AudioClip countUpSound;

    // カウント終了時の通常達成音
    [SerializeField] private AudioClip countFinishSound;

    // NEW RECORD専用達成音
    [SerializeField] private AudioClip newRecordFinishSound;

    [Range(0f, 1f)]
    [SerializeField] private float countUpVolume = 0.7f;

    [Range(0f, 1f)]
    [SerializeField] private float finishVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float newRecordFinishVolume = 1f;

    private Vector3 originalScale;

    private Coroutine animationCoroutine;


    private void Awake()
    {
        if (panel == null)
        {
            panel = GetComponent<RectTransform>();
        }

        originalScale =
            panel.localScale;
    }


    // =========================================
    // TIME ATTACK用
    // =========================================

    public void PlayTime(
    float targetTime,
    bool isNewRecord)
    {
        StartAnimation(
            targetTime,
            true,
            isNewRecord
        );
    }


    // =========================================
    // ENDLESS用
    // =========================================

    public void PlayScore(
     int targetScore,
     bool isNewRecord)
    {
        StartAnimation(
            targetScore,
            false,
            isNewRecord
        );
    }


    // =========================================
    // 開始
    // =========================================

    private void StartAnimation(
    float targetValue,
    bool isTime,
    bool isNewRecord)
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(
                animationCoroutine
            );
        }

        animationCoroutine =
            StartCoroutine(
                PlayAnimation(
                    targetValue,
                    isTime,
                    isNewRecord
                )
            );
    }


    // =========================================
    // 全体演出
    // =========================================

    private IEnumerator PlayAnimation
            (float targetValue,
            bool isTime,
            bool isNewRecord)
    {
        // =====================================
        // 初期状態
        // =====================================
        if (newRecordObject != null)
        {
            newRecordObject.SetActive(false);
        }

        panel.localScale =
            originalScale *
            startScale;


        panel.localRotation =
            Quaternion.Euler(
                0f,
                0f,
                startRotation
            );


        if (mainText != null)
        {
            if (isTime)
            {
                mainText.text =
                    "0.00s";
            }
            else
            {
                mainText.text =
                    "0";
            }
        }


        // =====================================
        // 0.2 → 1.1
        //
        // 同時に -180° → 0°
        // =====================================

        float time = 0f;


        Vector3 start =
            originalScale *
            startScale;


        Vector3 overshoot =
            originalScale *
            overshootScale;


        while (time < growTime)
        {
            time +=
                Time.unscaledDeltaTime;


            float t =
                Mathf.Clamp01(
                    time /
                    growTime
                );


            // 最初速く、最後ゆっくり
            float easedT =
                1f -
                Mathf.Pow(
                    1f - t,
                    3f
                );


            // 大きさ
            panel.localScale =
                Vector3.Lerp(
                    start,
                    overshoot,
                    easedT
                );


            // 回転
            float rotation =
                Mathf.Lerp(
                    startRotation,
                    0f,
                    easedT
                );


            panel.localRotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    rotation
                );


            yield return null;
        }


        panel.localScale =
            overshoot;

        panel.localRotation =
            Quaternion.identity;


        // =====================================
        // 1.1 → 1.0
        // =====================================

        time = 0f;


        while (time < settleTime)
        {
            time +=
                Time.unscaledDeltaTime;


            float t =
                Mathf.Clamp01(
                    time /
                    settleTime
                );


            panel.localScale =
                Vector3.Lerp(
                    overshoot,
                    originalScale,
                    t
                );


            yield return null;
        }


        panel.localScale =
            originalScale;


        // =====================================
        // 少し待ってカウント開始
        // =====================================

        yield return
            new WaitForSecondsRealtime(
                countUpDelay
            );


        // =====================================
        // カウントアップ
        // =====================================

        PlayCountUpSound();

        yield return StartCoroutine(CountUp(targetValue, isTime));

        // =====================================
        // カウントアップ終了
        // NEW RECORD表示
        // =====================================
        StopCountUpSound();


        // =====================================
        // 通常記録かNEW RECORDかでSE変更
        // =====================================
        PlayFinishSound(isNewRecord);


        // =====================================
        // NEW RECORD表示
        // =====================================
        if (newRecordObject != null &&
            isNewRecord)
        {
            newRecordObject.SetActive(true);
        }


        animationCoroutine = null;
    }
    // =========================================
    // カウントアップSE開始
    // =========================================

    private void PlayCountUpSound()
    {
        if (audioSource == null ||
            countUpSound == null)
        {
            return;
        }


       
        audioSource.Stop();


        audioSource.clip =
            countUpSound;

        audioSource.volume =
            countUpVolume;

        // カウント中はループ
        audioSource.loop = true;

        audioSource.Play();
    }


    // =========================================
    // カウントアップSE停止
    // =========================================

    private void StopCountUpSound()
    {
        if (audioSource == null)
            return;


        audioSource.Stop();

        audioSource.loop = false;

        audioSource.clip = null;
    }

    // =========================================
    // カウント終了SE
    // =========================================

    private void PlayFinishSound(bool isNewRecord)
    {
        if (audioSource == null)
            return;


        audioSource.loop = false;


        // =====================================
        // NEW RECORD
        // =====================================
        if (isNewRecord)
        {
            if (newRecordFinishSound != null)
            {
                audioSource.PlayOneShot(
                    newRecordFinishSound,
                    newRecordFinishVolume
                );

                return;
            }
        }


        // =====================================
        // 通常記録
        // =====================================
        if (countFinishSound != null)
        {
            audioSource.PlayOneShot(
                countFinishSound,
                finishVolume
            );
        }
    }

    // =========================================
    // 数字を0から増やす
    // =========================================

    private IEnumerator CountUp(
        float targetValue,
        bool isTime)
    {
        if (mainText == null)
            yield break;


        float time = 0f;


        while (time < countUpDuration)
        {
            time +=
                Time.unscaledDeltaTime;


            float t =
                Mathf.Clamp01(
                    time /
                    countUpDuration
                );


            // 最後にゆっくり止まる
            float easedT =
                1f -
                Mathf.Pow(
                    1f - t,
                    3f
                );


            float value =
                Mathf.Lerp(
                    0f,
                    targetValue,
                    easedT
                );


            if (isTime)
            {
                mainText.text =
                    value.ToString("F2") +
                    "s";
            }
            else
            {
                mainText.text =
                    Mathf.FloorToInt(
                        value
                    ).ToString();
            }


            yield return null;
        }


        // =====================================
        // 最後は正確な数値
        // =====================================

        if (isTime)
        {
            mainText.text =
                targetValue.ToString("F2") +
                "s";
        }
        else
        {
            mainText.text =
                Mathf.RoundToInt(
                    targetValue
                ).ToString();
        }
    }


    private void OnDisable()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(
                animationCoroutine
            );

            animationCoroutine = null;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.loop = false;
        }

        if (panel != null)
        {
            panel.localScale =
                originalScale;

            panel.localRotation =
                Quaternion.identity;
        }
    }
}