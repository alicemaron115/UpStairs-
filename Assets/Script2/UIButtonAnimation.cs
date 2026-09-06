using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonAnimation : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler,
    ISelectHandler,
    IDeselectHandler
{
    [Header("大きさ")]
    [SerializeField] private float normalScale = 1f;
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float pressedScale = 0.93f;

    [Header("アニメーション速度")]
    [SerializeField] private float animationTime = 0.1f;

    private RectTransform rectTransform;
    private Coroutine scaleCoroutine;

    private bool isHovering = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        rectTransform.localScale =
            Vector3.one * normalScale;
    }

    // =========================
    // マウスが乗った
    // =========================
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;

        ChangeScale(hoverScale);
    }

    // =========================
    // マウスが離れた
    // =========================
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;

        ChangeScale(normalScale);

    }


    // =========================
    // ボタンを押した
    // =========================
    public void OnPointerDown(PointerEventData eventData)
    {
        ChangeScale(pressedScale);
    }

    // =========================
    // ボタンを離した
    // =========================
    public void OnPointerUp(PointerEventData eventData)
    {
        if (isHovering)
        {
            ChangeScale(hoverScale);
        }
        else
        {
            ChangeScale(normalScale);
        }
    }

    // =========================
    // キーボードなどで選択
    // =========================
    public void OnSelect(BaseEventData eventData)
    {
        ChangeScale(hoverScale);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        ChangeScale(normalScale);
    }

    // =========================
    // 大きさ変更
    // =========================
    private void ChangeScale(float targetScale)
    {
        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
        }

        scaleCoroutine =
            StartCoroutine(
                ScaleAnimation(targetScale)
            );
    }

    // =========================
    // なめらかに拡大縮小
    // =========================
    private IEnumerator ScaleAnimation(
        float targetScale)
    {
        Vector3 startScale =
            rectTransform.localScale;

        Vector3 endScale =
            Vector3.one * targetScale;

        float timer = 0f;

        while (timer < animationTime)
        {
            timer += Time.unscaledDeltaTime;

            float t =
                timer / animationTime;

            t = Mathf.SmoothStep(
                0f,
                1f,
                t
            );

            rectTransform.localScale =
                Vector3.Lerp(
                    startScale,
                    endScale,
                    t
                );

            yield return null;
        }

        rectTransform.localScale =
            endScale;
    }
}