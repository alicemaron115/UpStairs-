using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TitleMenuKeyboard : MonoBehaviour
{
    [SerializeField] private Button firstButton;

    private void Start()
    {
        if (firstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(
                firstButton.gameObject
            );
        }
    }
}