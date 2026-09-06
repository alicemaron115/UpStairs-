using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("階段管理")]
    [SerializeField] private StairManager stairManager;

    [Header("ゲーム中UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    [Header("ゲームオーバーUI")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;

    private int highScore;
    private int lastScore = -1;

    private const string HighScoreKey = "InfiniteStairsHighScore";

    private void Start()
    {
        // 保存されているハイスコアを読み込む
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        UpdateHighScoreText();
        UpdateScoreText();
    }

    private void Update()
    {
        if (stairManager == null)
            return;

        int currentScore = stairManager.StairCount;

        // スコアが変わった時だけ表示更新
        if (currentScore != lastScore)
        {
            lastScore = currentScore;

            UpdateScoreText();
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText == null || stairManager == null)
            return;

        scoreText.text = stairManager.StairCount.ToString();
    }

    private void UpdateHighScoreText()
    {
        if (highScoreText != null)
        {
            highScoreText.text =
                "BEST:" +
                highScore;
        }
    }

    // ゲームオーバーした時に呼ぶ
    public void OnGameOver()
    {
        if (stairManager == null)
            return;

        int finalScore = stairManager.StairCount;

        // ハイスコア更新
        if (finalScore > highScore)
        {
            highScore = finalScore;

            PlayerPrefs.SetInt(
                HighScoreKey,
                highScore
            );

            PlayerPrefs.Save();
        }

        // 最終スコア
        if (finalScoreText != null)
        {
            finalScoreText.text =
                "SCORE:" +
                finalScore;
        }

        // ベストスコア
        if (bestScoreText != null)
        {
            bestScoreText.text =
                "BEST:" +
                highScore;
        }

        UpdateHighScoreText();
    }

    // テスト用：ハイスコアを消したい時
    public void ResetHighScore()
    {
        highScore = 0;

        PlayerPrefs.DeleteKey(HighScoreKey);
        PlayerPrefs.Save();

        UpdateHighScoreText();

        Debug.Log("ハイスコアをリセットしました");
    }
}