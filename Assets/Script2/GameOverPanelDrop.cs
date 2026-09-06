using System.Collections;
using UnityEngine;

public class GameOverPanelDrop : MonoBehaviour
{
    [Header("落下")]
    [SerializeField] private float startYOffset = 900f;
    [SerializeField] private float dropTime = 0.35f;

    [Header("最初の大きさ")]
    [SerializeField] private float startScale = 0.95f;


    [Header("画面揺れ")]
    [SerializeField] private RectTransform shakeTarget;

    [SerializeField] private float shakeDuration = 0.15f;
    [SerializeField] private float shakeStrength = 12f;


    private RectTransform rectTransform;

    private Vector2 originalPosition;
    private Vector3 originalScale;

    private Vector2 shakeOriginalPosition;

    private Coroutine animationCoroutine;


    private void Awake()
    {
        rectTransform =
            GetComponent<RectTransform>();

        originalPosition =
            rectTransform.anchoredPosition;

        originalScale =
            rectTransform.localScale;


        if (shakeTarget != null)
        {
            shakeOriginalPosition =
                shakeTarget.anchoredPosition;
        }
    }


    private void OnEnable()
    {
        if (rectTransform == null)
            return;


        // =====================================
        // 最初は画面の上
        // =====================================

        rectTransform.anchoredPosition =
            originalPosition +
            new Vector2(
                0f,
                startYOffset
            );


        rectTransform.localScale =
            originalScale * startScale;


        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }


        animationCoroutine =
            StartCoroutine(
                DropAnimation()
            );
    }


    // =========================================
    // 上から落下
    // =========================================

    private IEnumerator DropAnimation()
    {
        float time = 0f;

        Vector2 startPosition =
            rectTransform.anchoredPosition;


        while (time < dropTime)
        {
            time += Time.unscaledDeltaTime;

            float t =
                Mathf.Clamp01(
                    time / dropTime
                );


            // 最初速く、最後ゆっくり
            float easedT =
                1f -
                Mathf.Pow(
                    1f - t,
                    3f
                );


            rectTransform.anchoredPosition =
                Vector2.Lerp(
                    startPosition,
                    originalPosition,
                    easedT
                );


            rectTransform.localScale =
                Vector3.Lerp(
                    originalScale * startScale,
                    originalScale,
                    easedT
                );


            yield return null;
        }


        // =====================================
        // 着地！
        // =====================================

        rectTransform.anchoredPosition =
            originalPosition;

        rectTransform.localScale =
            originalScale;


        // ここで画面をドンッと揺らす
        yield return StartCoroutine(
            ShakeScreen()
        );


        animationCoroutine = null;
    }


    // =========================================
    // 画面揺れ
    // =========================================

    private IEnumerator ShakeScreen()
    {
        if (shakeTarget == null)
            yield break;


        float time = 0f;


        while (time < shakeDuration)
        {
            time += Time.unscaledDeltaTime;


            float strength =
                1f -
                (time / shakeDuration);


            Vector2 randomPosition =
                Random.insideUnitCircle *
                shakeStrength *
                strength;


            shakeTarget.anchoredPosition =
                shakeOriginalPosition +
                randomPosition;


            yield return null;
        }


        // 元の位置に戻す
        shakeTarget.anchoredPosition =
            shakeOriginalPosition;
    }


    private void OnDisable()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);

            animationCoroutine = null;
        }


        if (shakeTarget != null)
        {
            shakeTarget.anchoredPosition =
                shakeOriginalPosition;
        }
    }
}