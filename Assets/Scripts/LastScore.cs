using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LastScore : MonoBehaviour
{
   
   
   public TextMeshProUGUI _lastScore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float finalScore = TargetShooter1.instance._score;
        _lastScore.text = finalScore.ToString("N0");
    }

}
