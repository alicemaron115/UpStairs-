using UnityEngine;
using UnityEngine.EventSystems;

public class SliderHandleAnimation : MonoBehaviour,
    ISelectHandler,
    IDeselectHandler,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("Handle")]
    [SerializeField] private RectTransform handle;

    [Header("Scale")]
    [SerializeField] private float normalScale = 1f;
    [SerializeField] private float selectedScale = 1.25f;

    [Header("Animation")]
    [SerializeField] private float animationSpeed = 12f;

    private Vector3 targetScale;

    private bool isSelected = false;


    private void Start()
    {
        targetScale =
            Vector3.one * normalScale;

        if (handle != null)
        {
            handle.localScale =
                targetScale;
        }
    }


    private void Update()
    {
        if (handle == null)
            return;

        // なめらかに大きさ変更
        handle.localScale =
            Vector3.Lerp(
                handle.localScale,
                targetScale,
                Time.unscaledDeltaTime * animationSpeed
            );
    }


    // =========================================
    // キーボードで選択
    // =========================================
    public void OnSelect(
        BaseEventData eventData)
    {
        isSelected = true;

        targetScale =
            Vector3.one * selectedScale;
    }


    // =========================================
    // 選択解除
    // =========================================
    public void OnDeselect(
        BaseEventData eventData)
    {
        isSelected = false;

        targetScale =
            Vector3.one * normalScale;
    }


    // =========================================
    // マウスを乗せた
    // =========================================
    public void OnPointerEnter(
        PointerEventData eventData)
    {
        targetScale =
            Vector3.one * selectedScale;

        // マウスで触ったSliderも選択状態にする
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(
                gameObject
            );
        }
    }


    // =========================================
    // マウスが離れた
    // =========================================
    public void OnPointerExit(
        PointerEventData eventData)
    {
        // キーボード選択中なら大きいまま
        if (isSelected)
        {
            targetScale =
                Vector3.one * selectedScale;
        }
        else
        {
            targetScale =
                Vector3.one * normalScale;
        }
    }
}