using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GhostToggleVisual : MonoBehaviour,
    ISelectHandler,
    IDeselectHandler,
    IPointerEnterHandler
{
    [Header("Toggle")]
    [SerializeField] private Toggle toggle;

    [Header("Track")]
    [SerializeField] private Image trackImage;

    [Header("Handle")]
    [SerializeField] private RectTransform handle;

    [Header("Text")]
    [SerializeField] private TextMeshProUGUI stateText;

    [Header("Handle Position")]
    [SerializeField] private float offX = -55f;
    [SerializeField] private float onX = 55f;

    [Header("Animation")]
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private float normalScale = 1f;
    [SerializeField] private float selectedScale = 1.08f;

    [Header("Color")]
    [SerializeField]
    private Color onColor =
        new Color(0f, 1f, 1f, 1f);

    [SerializeField]
    private Color offColor =
        Color.black;

    [SerializeField]
    private Color handleOnColor =
        Color.white;

    [SerializeField]
    private Color handleOffColor = Color.darkGray;
        //new Color(1f, 0.25f, 0.7f, 1f);

    private Image handleImage;

    private Vector2 targetPosition;
    private Vector3 targetScale;


    private void Awake()
    {
        if (toggle == null)
        {
            toggle =
                GetComponent<Toggle>();
        }

        if (handle != null)
        {
            handleImage =
                handle.GetComponent<Image>();
        }

        targetScale =
            Vector3.one * normalScale;
    }


    private void Start()
    {
        if (toggle == null)
            return;

        toggle.onValueChanged.AddListener(
            OnToggleChanged
        );

        UpdateVisual(
            toggle.isOn,
            true
        );
    }


    private void Update()
    {
        if (handle != null)
        {
            handle.anchoredPosition =
                Vector2.Lerp(
                    handle.anchoredPosition,
                    targetPosition,
                    Time.unscaledDeltaTime *
                    moveSpeed
                );
        }

        transform.localScale =
            Vector3.Lerp(
                transform.localScale,
                targetScale,
                Time.unscaledDeltaTime *
                moveSpeed
            );
    }


    private void OnToggleChanged(bool isOn)
    {
        UpdateVisual(
            isOn,
            false
        );
    }


    private void UpdateVisual(
        bool isOn,
        bool instant)
    {
        float x =
            isOn
            ? onX
            : offX;

        targetPosition =
            new Vector2(
                x,
                handle != null
                    ? handle.anchoredPosition.y
                    : 0f
            );


        if (instant &&
            handle != null)
        {
            handle.anchoredPosition =
                targetPosition;
        }


        // Track
        if (trackImage != null)
        {
            trackImage.color =
                isOn
                ? onColor
                : offColor;
        }


        // Handle
        if (handleImage != null)
        {
            handleImage.color =
                isOn
                ? handleOnColor
                : handleOffColor;
        }


        // ON / OFF
        if (stateText != null)
        {
            stateText.text =
                isOn
                ? "ON"
                : "OFF";

            stateText.color =
                isOn
                ? onColor
                : handleOffColor;
        }
    }


    // =========================================
    // キーボード選択
    // =========================================

    public void OnSelect(
        BaseEventData eventData)
    {
        targetScale =
            Vector3.one *
            selectedScale;
    }


    public void OnDeselect(
        BaseEventData eventData)
    {
        targetScale =
            Vector3.one *
            normalScale;
    }


    // =========================================
    // マウスHover
    // =========================================

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        if (EventSystem.current != null)
        {
            EventSystem.current
                .SetSelectedGameObject(
                    gameObject
                );
        }
    }


    private void OnDestroy()
    {
        if (toggle != null)
        {
            toggle.onValueChanged
                .RemoveListener(
                    OnToggleChanged
                );
        }
    }
    public void RefreshVisual()
    {
        if (toggle == null)
            return;

        UpdateVisual(
            toggle.isOn,
            true
        );
    }
}