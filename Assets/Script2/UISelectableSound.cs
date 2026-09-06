using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UISelectableSound : MonoBehaviour,
    IPointerEnterHandler,
    IPointerClickHandler,
    ISubmitHandler
{
    private int lastHoverSoundFrame = -1;
    private int lastClickSoundFrame = -1;

    // 前フレームで選択されていたか
    private bool wasSelected = false;


    private void Start()
    {
        if (EventSystem.current != null)
        {
            wasSelected =
                EventSystem.current.currentSelectedGameObject ==
                gameObject;
        }
    }


    private void LateUpdate()
    {
        if (EventSystem.current == null)
            return;


        bool isSelected =
            EventSystem.current.currentSelectedGameObject ==
            gameObject;


        // =====================================
        // キーボードで新しく選択された
        // =====================================
        if (isSelected && !wasSelected)
        {
            if (Keyboard.current != null)
            {
                bool keyboardNavigation =
                    Keyboard.current.upArrowKey.isPressed ||
                    Keyboard.current.downArrowKey.isPressed ||
                    Keyboard.current.leftArrowKey.isPressed ||
                    Keyboard.current.rightArrowKey.isPressed;


                if (keyboardNavigation)
                {
                    PlayHoverSound();
                }
            }
        }


        wasSelected = isSelected;
    }


    // =========================================
    // マウスを乗せた
    // =========================================
    public void OnPointerEnter(
        PointerEventData eventData)
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(
                gameObject
            );
        }


        PlayHoverSound();
    }


    // =========================================
    // マウスクリック
    // =========================================
    public void OnPointerClick(
        PointerEventData eventData)
    {
        PlayClickSound();
    }


    // =========================================
    // キーボード決定
    // Space / EnterなどSubmitに設定したキー
    // =========================================
    public void OnSubmit(
        BaseEventData eventData)
    {
        PlayClickSound();
    }


    // =========================================
    // 選択SE
    // =========================================
    private void PlayHoverSound()
    {
        // 同じフレームで二重再生防止
        if (lastHoverSoundFrame == Time.frameCount)
            return;


        lastHoverSoundFrame =
            Time.frameCount;


        if (UIAudioManager.Instance != null)
        {
            UIAudioManager.Instance.PlayHover();
        }
    }


    // =========================================
    // 決定SE
    // =========================================
    private void PlayClickSound()
    {
        // 同じフレームで二重再生防止
        if (lastClickSoundFrame == Time.frameCount)
            return;


        lastClickSoundFrame =
            Time.frameCount;


        if (UIAudioManager.Instance != null)
        {
            UIAudioManager.Instance.PlayClick();
        }
    }
}