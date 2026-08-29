using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI successRateText;

    //[SerializeField] private float _score;
    //[SerializeField] private float _successRate;
    public TargetShooter1 targetShooter1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (targetShooter1 == null) targetShooter1 = FindAnyObjectByType<TargetShooter1>();
    } 
    

    // Update is called once per frame
    private void Update()
    {
        scoreText.text = targetShooter1._score.ToString("N0");
        successRateText.text = targetShooter1.intRate.ToString() + "%";
    }
}
