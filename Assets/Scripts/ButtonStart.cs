using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ButtonStart : MonoBehaviour
{
    [SerializeField]private Button _button;
    public Timer timer;

    void Start()
    {
        gameObject.SetActive(true);
        _button.onClick.AddListener(TaskOnClick);
        
    }
    // Update is called once per frame

    private void TaskOnClick()
    {
        timer.StartTimereee();
        gameObject.SetActive(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
