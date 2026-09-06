using System.Collections;
using UnityEngine;

public class NewRecordPuchunEffect : MonoBehaviour
{
    [Header("Root")]
    [SerializeField] private GameObject puchunRoot;

    [Header("Black")]
    [SerializeField] private CanvasGroup blackCanvasGroup;

    [Header("Flash")]
    [SerializeField] private RectTransform flashRect;
    [SerializeField] private CanvasGroup flashCanvasGroup;

    [Header("SE")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip puchunSound;

    [Range(0f, 1f)]
    [SerializeField] private float soundVolume = 1f;

    [Header("Timing")]
    [SerializeField] private float flashAppearTime = 0.05f;
    [SerializeField] private float flashHoldTime = 0.06f;

    // 閉じる時間
    [SerializeField] private float flashCloseTime = 0.10f;

    [SerializeField] private float blackHoldTime = 0.35f;
    [SerializeField] private float blackFadeOutTime = 0.12f;

    [Header("Flash Scale")]
    [SerializeField]
    private Vector3 flashStartScale =
        new Vector3(1.4f, 0.7f, 1f);

    [SerializeField]
    private Vector3 flashPeakScale =
        new Vector3(1.0f, 1.0f, 1f);

    // 閉じた時の大きさ
    // Xをかなり小さくするのがポイント
    [SerializeField]
    private Vector3 flashCloseScale =
        new Vector3(0.02f, 1.15f, 1f);

    // 最後に完全に消える時
    [SerializeField]
    private Vector3 flashEndScale =
        new Vector3(0f, 0.9f, 1f);


    private void Start()
    {
        ResetVisual();
    }

    private void ResetVisual()
    {
        if (puchunRoot != null)
            puchunRoot.SetActive(false);

        if (blackCanvasGroup != null)
            blackCanvasGroup.alpha = 0f;

        if (flashCanvasGroup != null)
            flashCanvasGroup.alpha = 0f;

        if (flashRect != null)
            flashRect.localScale = flashStartScale;
    }

    public IEnumerator PlayEffect()
    {
        if (puchunRoot == null ||
            blackCanvasGroup == null ||
            flashCanvasGroup == null ||
            flashRect == null)
        {
            yield break;
        }

        puchunRoot.SetActive(true);

        // 初期状態
        blackCanvasGroup.alpha = 1f;
        flashCanvasGroup.alpha = 0f;
        flashRect.localScale = flashStartScale;

        // プチュンSE
        if (audioSource != null && puchunSound != null)
        {
            audioSource.PlayOneShot(
                puchunSound,
                soundVolume
            );
        }

        // ============================
        // 1. 光が出る
        // ============================
        yield return StartCoroutine(
            AnimateFlash(
                0f,
                1f,
                flashStartScale,
                flashPeakScale,
                flashAppearTime
            )
        );

        // 少し止める
        yield return new WaitForSecondsRealtime(
            flashHoldTime
        );

        // ============================
        // 2. 光が中央に閉じる
        // ============================
        yield return StartCoroutine(
            AnimateFlash(
                1f,
                0.9f,
                flashPeakScale,
                flashCloseScale,
                flashCloseTime
            )
        );

        // ============================
        // 3. 最後に点みたいに消える
        // ============================
        yield return StartCoroutine(
            AnimateFlash(
                0.9f,
                0f,
                flashCloseScale,
                flashEndScale,
                0.04f
            )
        );

        // ============================
        // 4. 黒画面を少し保持
        // ============================
        yield return new WaitForSecondsRealtime(
            blackHoldTime
        );

        // ============================
        // 5. 黒をフェードアウト
        // ============================
        float time = 0f;

        while (time < blackFadeOutTime)
        {
            time += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                time / blackFadeOutTime
            );

            blackCanvasGroup.alpha =
                Mathf.Lerp(1f, 0f, t);

            yield return null;
        }

        blackCanvasGroup.alpha = 0f;

        ResetVisual();
    }

    private IEnumerator AnimateFlash(
        float startAlpha,
        float endAlpha,
        Vector3 startScale,
        Vector3 endScale,
        float duration)
    {
        float time = 0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                time / duration
            );

            // EaseOut
            float easedT =
                1f - Mathf.Pow(1f - t, 3f);

            flashCanvasGroup.alpha =
                Mathf.Lerp(
                    startAlpha,
                    endAlpha,
                    easedT
                );

            flashRect.localScale =
                Vector3.Lerp(
                    startScale,
                    endScale,
                    easedT
                );

            yield return null;
        }

        flashCanvasGroup.alpha = endAlpha;
        flashRect.localScale = endScale;
    }
}