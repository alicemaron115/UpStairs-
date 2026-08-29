using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTitle : MonoBehaviour
{
    private Button buttonnn;
    [SerializeField] private GameObject soundPrefab;
    void Start()
    {
        buttonnn = GetComponent<Button>();
        buttonnn.onClick.AddListener(SceneMovement);
    }

    private void SceneMovement()
    {
        Instantiate(soundPrefab);
        SceneManager.LoadScene("TitleScene");
    }
}