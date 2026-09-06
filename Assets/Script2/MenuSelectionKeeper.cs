using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuSelectionKeeper : MonoBehaviour
{
    [SerializeField] private Button firstButton;

    private GameObject lastSelected;


    private void Start()
    {
        SelectFirstButton();
    }


    private void Update()
    {
        if (EventSystem.current == null)
            return;


        // 現在選択されているものを記憶
        if (EventSystem.current.currentSelectedGameObject != null)
        {
            lastSelected =
                EventSystem.current.currentSelectedGameObject;

            return;
        }


        if (Keyboard.current == null)
            return;


        // 選択が無い状態で矢印キーが押された
        if (
            Keyboard.current.upArrowKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame ||
            Keyboard.current.leftArrowKey.wasPressedThisFrame ||
            Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            if (lastSelected != null)
            {
                EventSystem.current.SetSelectedGameObject(
                    lastSelected
                );
            }
            else
            {
                SelectFirstButton();
            }
        }
    }


    private void SelectFirstButton()
    {
        if (firstButton == null ||
            EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(
            firstButton.gameObject
        );

        lastSelected =
            firstButton.gameObject;
    }
}