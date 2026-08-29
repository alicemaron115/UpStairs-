using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]Transform CameraHolder;
    [SerializeField]float mouseSensitivity;
    float verticalLookRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mouseSensitivity = PlayerPrefs.GetFloat("sensitivity",0.1f);
        Debug.Log(mouseSensitivity);
    }
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up * Input.GetAxisRaw("Mouse X") * mouseSensitivity);
        verticalLookRotation -= Input.GetAxisRaw("Mouse Y") * mouseSensitivity;
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -90f, 90f);
        CameraHolder.localEulerAngles = new Vector3(verticalLookRotation, 0, 0);
    }
}
