using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private PlayerWarpController playerController;

    [Header("Stair")]
    [SerializeField] private StairManager stairManager;

    [Header("START UI")]
    [SerializeField] private TextMeshProUGUI startText;

    [SerializeField] private float blinkSpeed = 2f;

    [Range(0f, 1f)]
    [SerializeField] private float minAlpha = 0.25f;

    [Header("ゲーム中UIまとめ")]
    [SerializeField] private GameObject gameplayUI;
    [Header("ゲーム中UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI modeText;
    [SerializeField] private TextMeshProUGUI bestScoreText;

    [Header("GAME OVER")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI gameOverResultText;

    [Header("RESULT")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TextMeshProUGUI resultTitleText;
    [SerializeField] private TextMeshProUGUI resultMainText;
    [SerializeField] private TextMeshProUGUI resultBestText;
    [SerializeField] private TextMeshProUGUI newRecordText;
    [Header("NEW RECORD アニメーション")]
    [SerializeField] private float newRecordBlinkSpeed = 4f;

    [Range(0f, 1f)]
    [SerializeField] private float newRecordMinAlpha = 0.3f;

    [SerializeField] private float newRecordMinScale = 0.9f;
    [SerializeField] private float newRecordMaxScale = 1.15f;

    [Header("TIME ATTACK")]
    [SerializeField] private int timeAttackGoal = 50;

    [Header("RESULT ANIMATION")]
    [SerializeField]
    private ResultPanelAnimation resultPanelAnimation;

    [Header("ENDLESS スコア演出")]
    [SerializeField] private GameObject smallFireEffect;
    [SerializeField] private GameObject bigFireEffect;

    [SerializeField] private Color normalScoreColor = Color.white;

    // 100段～
    [SerializeField] private Color fireColor1 = new Color(1f, 0.85f, 0.1f);
    [SerializeField] private Color fireColor2 = new Color(1f, 0.35f, 0.05f);

    // 300段～
    [SerializeField] private Color superFireColor1 = new Color(1f, 0.95f, 0.2f);
    [SerializeField] private Color superFireColor2 = new Color(1f, 0.05f, 0.02f);

    [Header("NEW RECORD プチュン演出")]
    [SerializeField]
    private NewRecordPuchunEffect newRecordPuchunEffect;

    [Header("GAME OVER SE")]
    [SerializeField] private AudioSource gameOverAudioSource;

    // 80%で鳴る通常SE
    [SerializeField] private AudioClip normalGameOverSound;

    // 20%で鳴るレアSE
    [SerializeField] private AudioClip rareGameOverSound;

    [Range(0f, 1f)]
    [SerializeField] private float gameOverVolume = 1f;

    [Header("TIME ATTACK GHOST")]
    [SerializeField]
    private GhostRecorder ghostRecorder;

    [SerializeField]
    private TimeAttackGhostPlayer ghostPlayer;


    // 最後に記録した段数
    private int lastRecordedGhostStair = 0;

    private RectTransform scoreRect;

    private Vector3 scoreOriginalScale;
    private Vector2 scoreOriginalPosition;

    private float elapsedTime = 0f;

    private bool gameStarted = false;
    private bool gameEnded = false;

    private int lastScore = -1;


    private void Start()
    {

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.None;

        Time.timeScale = 1f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(false);

       
        if (newRecordText != null)
            newRecordText.gameObject.SetActive(false);

        if (startText != null)
            startText.gameObject.SetActive(true);

        if (playerController != null)
            playerController.DisableInput();

        SetupMode();

        if (scoreText != null)
        {
            scoreRect = scoreText.rectTransform;

            scoreOriginalScale =
                scoreRect.localScale;

            scoreOriginalPosition =
                scoreRect.anchoredPosition;

            normalScoreColor =
                scoreText.color;
        }

        if (smallFireEffect != null)
        {
            smallFireEffect.SetActive(false);
        }

        if (bigFireEffect != null)
        {
            bigFireEffect.SetActive(false);
        }
        UpdateBestScore();
    }


    private void Update()
    {

        // ============================
        // ゲーム開始前
        // ============================

        if (!gameStarted)
        {
            UpdateStartTextBlink();

            if (Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                StartGame();
            }

            return;
        }

        UpdateNewRecordBlink();
        // ゲーム終了後
        if (gameEnded)
            return;


        UpdateScore();
        UpdateEndlessScoreEffect();

        // TIME ATTACKのみ計測
        if (GameModeData.CurrentMode ==
            GameModeData.GameMode.TimeAttack)
        {
            UpdateTimeAttack();
        }
    }

    private IEnumerator ShowTimeAttackResultSequence(
    float clearTime,
    float bestTime,
    bool isNewRecord)
    {
        // =====================================
        // NEW RECORDだけプチュン
        // =====================================

        if (isNewRecord &&
            newRecordPuchunEffect != null)
        {
            yield return StartCoroutine(
                newRecordPuchunEffect.PlayEffect()
            );
        }


        // =====================================
        // プチュン終了後
        // ResultPanel表示
        // =====================================

        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }


        if (resultTitleText != null)
        {
            resultTitleText.text =
                "TIME ATTACK RESULT";
        }


        if (resultBestText != null)
        {
            resultBestText.text =
                bestTime.ToString("F2") +
                "s";
        }


        // 最初はNEW RECORDを隠す
        // カウント終了時に
        // ResultPanelAnimationが表示してくれる
        if (newRecordText != null)
        {
            newRecordText.gameObject.SetActive(false);

            newRecordText.text =
                "NEW RECORD!";
        }


        // =====================================
        // 回転＋拡大＋カウントアップ開始
        // =====================================

        if (resultPanelAnimation != null)
        {
            resultPanelAnimation.PlayTime(
                clearTime,
                isNewRecord
            );
        }
    }

    private IEnumerator ShowEndlessResultSequence(
    int score,
    int best,
    bool isNewRecord)
    {
        // =====================================
        // NEW RECORDならプチュン演出
        // =====================================
        if (isNewRecord &&
            newRecordPuchunEffect != null)
        {
            yield return StartCoroutine(
                newRecordPuchunEffect.PlayEffect()
            );
        }


        // =====================================
        // リザルトパネル表示
        // =====================================
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }


        if (resultTitleText != null)
        {
            resultTitleText.text =
                "ENDLESS RESULT";
        }


        if (resultBestText != null)
        {
            resultBestText.text =
                best.ToString();
        }


        // =====================================
        // NEW RECORDは最初は隠す
        // カウント終了時に表示される
        // =====================================
        if (newRecordText != null)
        {
            newRecordText.gameObject.SetActive(false);

            newRecordText.text =
                "NEW RECORD!";
        }


        // =====================================
        // 回転＋拡大＋カウントアップ
        // =====================================
        if (resultPanelAnimation != null)
        {
            resultPanelAnimation.PlayScore(
                score,
                isNewRecord
            );
        }
    }
    private void UpdateEndlessScoreEffect()
    {
        if (scoreText == null || scoreRect == null)
            return;


        // TIME ATTACKでは演出しない
        if (GameModeData.CurrentMode !=
            GameModeData.GameMode.Endless)
        {
            ResetScoreEffect();
            return;
        }


        int score = stairManager.StairCount;


        // =====================================
        // 300段以上
        // めっちゃ燃える
        // =====================================
        if (score >= 300)
        {
            float colorT =
                (Mathf.Sin(Time.unscaledTime * 10f) + 1f) / 2f;

            scoreText.color =
                Color.Lerp(
                    superFireColor1,
                    superFireColor2,
                    colorT
                );


            // 激しく拡縮
            float scale =
                1f +
                Mathf.Sin(Time.unscaledTime * 12f)
                * 0.12f;

            scoreRect.localScale =
                scoreOriginalScale * scale;


            // 少し激しく揺らす
            float shakeX =
                Random.Range(-3f, 3f);

            float shakeY =
                Random.Range(-2f, 2f);

            scoreRect.anchoredPosition =
                scoreOriginalPosition +
                new Vector2(
                    shakeX,
                    shakeY
                );


            if (smallFireEffect != null)
            {
                smallFireEffect.SetActive(false);
            }

            if (bigFireEffect != null)
            {
                bigFireEffect.SetActive(true);
            }

            return;
        }


        // =====================================
        // 100～299段
        // 少し燃える
        // =====================================
        if (score >= 100)
        {
            float colorT =
                (Mathf.Sin(Time.unscaledTime * 5f) + 1f) / 2f;


            scoreText.color =
                Color.Lerp(
                    fireColor1,
                    fireColor2,
                    colorT
                );


            // 少しだけ拡縮
            float scale =
                1f +
                Mathf.Sin(Time.unscaledTime * 5f)
                * 0.04f;


            scoreRect.localScale =
                scoreOriginalScale * scale;


            // 軽く揺らす
            float shakeX =
                Random.Range(-1f, 1f);

            scoreRect.anchoredPosition =
                scoreOriginalPosition +
                new Vector2(
                    shakeX,
                    0f
                );


            if (smallFireEffect != null)
            {
                smallFireEffect.SetActive(true);
            }

            if (bigFireEffect != null)
            {
                bigFireEffect.SetActive(false);
            }

            return;
        }


        // =====================================
        // 0～99段
        // 通常
        // =====================================

        ResetScoreEffect();
    }
    // =====================================
    // ベストスコア表示
    // =====================================
    private void UpdateBestScore()
    {
        if (bestScoreText == null)
            return;


        // =====================================
        // TIME ATTACK
        // =====================================
        if (GameModeData.CurrentMode ==
            GameModeData.GameMode.TimeAttack)
        {
            // 記録があるか確認
            if (PlayerPrefs.HasKey("TimeAttackBest"))
            {
                float bestTime =
                    PlayerPrefs.GetFloat(
                        "TimeAttackBest"
                    );

                bestScoreText.text = "Best:" +
                    bestTime.ToString("F2") + "s";
            }
            else
            {
                // まだクリア記録がない
                bestScoreText.text =
                    "Best:--.--s";
            }

            return;
        }


        // =====================================
        // ENDLESS
        // =====================================
        if (GameModeData.CurrentMode ==
            GameModeData.GameMode.Endless)
        {
            int savedBest =
                PlayerPrefs.GetInt(
                    "EndlessBest",
                    0
                );

            int currentScore =
                stairManager.StairCount;

            // 現在のスコアがBESTを超えたら
            // ゲーム中表示も更新
            int displayBest =
                Mathf.Max(
                    savedBest,
                    currentScore
                );

            bestScoreText.text =
                "Best:" + displayBest.ToString();
        }
    }
    private void ResetScoreEffect()
    {
        if (scoreText != null)
        {
            scoreText.color =
                normalScoreColor;
        }


        if (scoreRect != null)
        {
            scoreRect.localScale =
                scoreOriginalScale;

            scoreRect.anchoredPosition =
                scoreOriginalPosition;
        }


        if (smallFireEffect != null)
        {
            smallFireEffect.SetActive(false);
        }


        if (bigFireEffect != null)
        {
            bigFireEffect.SetActive(false);
        }
    }
    private void UpdateStartTextBlink()
    {
        if (startText == null)
            return;

        // 0 ～ 1を行ったり来たり
        float t =
            (Mathf.Sin(Time.time * blinkSpeed) + 1f) / 2f;

        // 完全には消えないようにする
        float alpha =
            Mathf.Lerp(minAlpha, 1f, t);

        Color color = startText.color;

        color.a = alpha;

        startText.color = color;
    }

    private void UpdateNewRecordBlink()
    {
        if (newRecordText == null)
            return;

        if (!newRecordText.gameObject.activeSelf)
            return;


        // 0 ～ 1 を往復
        float t =
            (Mathf.Sin(Time.time * newRecordBlinkSpeed) + 1f) / 2f;


        // =========================
        // 透明度
        // =========================

        float alpha =
            Mathf.Lerp(
                newRecordMinAlpha,
                1f,
                t
            );

        Color color = newRecordText.color;

        color.a = alpha;

        newRecordText.color = color;


        // =========================
        // 大きさ
        // =========================

        float scale =
            Mathf.Lerp(
                newRecordMinScale,
                newRecordMaxScale,
                t
            );

        newRecordText.transform.localScale =
            new Vector3(
                scale,
                scale,
                1f
            );
    }
    // =================================
    // ゲーム開始
    // =================================

    private void StartGame()
    {
        gameStarted = true;

        if (startText != null)
        {
            // 念のため透明度を元に戻す
            Color color = startText.color;
            color.a = 1f;
            startText.color = color;

            // 非表示
            startText.gameObject.SetActive(false);
        }

        // 操作開始
        if (playerController != null)
        {
            playerController.EnableInput();
        }
        // =====================================
        // TIME ATTACK GHOST
        // =====================================

        if (
            GameModeData.CurrentMode ==
            GameModeData.GameMode.TimeAttack
        )
        {
            // タイマーを確実に0から
            elapsedTime = 0f;


            lastRecordedGhostStair =
                stairManager.StairCount;


            // =================================
            // 今回の走りを記録
            // =================================

            if (ghostRecorder != null)
            {
                ghostRecorder.BeginRecording();
            }


            // =================================
            // 過去BESTゴースト開始
            // =================================

            if (ghostPlayer != null)
            {
                ghostPlayer.BeginPlayback();
            }
        }
        Debug.Log("GAME START");
    }


    private void SetupMode()
    {
        if (GameModeData.CurrentMode ==
            GameModeData.GameMode.TimeAttack)
        {
            if (modeText != null)
                modeText.text = "TIME ATTACK";

            if (timerText != null)
                timerText.gameObject.SetActive(true);
        }
        else
        {
            if (modeText != null)
                modeText.text = "ENDLESS";

            if (timerText != null)
                timerText.gameObject.SetActive(false);
        }
    }


    private void UpdateScore()
    {
        int score = stairManager.StairCount;

        if (score == lastScore)
            return;

        lastScore = score;


        if (GameModeData.CurrentMode ==
            GameModeData.GameMode.TimeAttack)
        {
            scoreText.text =
                score + " / " + timeAttackGoal;
        }
        else
        {
            scoreText.text =
                score.ToString();


            // =============================
            // BEST表示
            // =============================

            int savedBest =
                PlayerPrefs.GetInt(
                    "EndlessBest",
                    0
                );

            int displayBest =
                Mathf.Max(
                    savedBest,
                    score
                );


            
        }
    }


    private void UpdateTimeAttack()
    {
        // =====================================
        // タイマー
        // =====================================

        elapsedTime +=
            Time.deltaTime;


        if (timerText != null)
        {
            timerText.text =
                elapsedTime.ToString("F2");
        }


        // =====================================
        // 現在の段数
        // =====================================

        int currentStair =
            stairManager.StairCount;


        // =====================================
        // PLAYERが新しい段へ移動した
        // =====================================

        if (
            currentStair >
            lastRecordedGhostStair
        )
        {
            // 基本的には1段ずつだけど
            // 念のため複数段にも対応
            for (
                int stair =
                    lastRecordedGhostStair + 1;

                stair <= currentStair;

                stair++
            )
            {
                if (ghostRecorder != null)
                {
                    ghostRecorder.RecordStep(
                        stair,
                        elapsedTime
                    );
                }
            }


            lastRecordedGhostStair =
                currentStair;
        }


        // =====================================
        // 過去BESTゴースト
        //
        // GameManagerと同じelapsedTimeを使うので
        // タイマーのズレが起きにくい
        // =====================================

        if (ghostPlayer != null)
        {
            ghostPlayer.UpdatePlayback(
                elapsedTime
            );
        }


        // =====================================
        // 50段クリア
        // =====================================

        if (
            currentStair >=
            timeAttackGoal
        )
        {
            TimeAttackClear();
        }
    }


    private void TimeAttackClear()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        if (gameEnded)
            return;

        gameEnded = true;

        // ゲームUIを消す
        if (gameplayUI != null)gameplayUI.SetActive(false);
        
        playerController.DisableInput();

        if (ghostPlayer != null)
        {
            ghostPlayer.StopPlayback();
        }

        // ランキングに今回のタイムを登録
        RankingData.AddTimeAttack(elapsedTime);

        float bestTime =
            PlayerPrefs.GetFloat(
                "TimeAttackBest",
                999999f
            );

        bool isNewRecord =
            elapsedTime < bestTime;


        if (isNewRecord)
        {
            bestTime =
                elapsedTime;


            // =====================================
            // BEST TIME保存
            // =====================================

            PlayerPrefs.SetFloat(
                "TimeAttackBest",
                bestTime
            );


            // =====================================
            // 今回の走りを
            // 新しいゴーストとして保存
            // =====================================

            if (ghostRecorder != null)
            {
                TimeAttackGhostData data =
                    ghostRecorder.CreateData(
                        elapsedTime
                    );


                TimeAttackGhostSave.Save(
                    data
                );
            }


            PlayerPrefs.Save();
        }


        StartCoroutine(
    ShowTimeAttackResultSequence(
        elapsedTime,
        bestTime,
        isNewRecord
    )
);

        if (newRecordText != null)
        {
            // 最初は隠す
            newRecordText.gameObject.SetActive(false);

            newRecordText.text =
                "NEW RECORD!";
        }
    }


    public void GameOver()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        playerController.DisableInput();

        if (
    GameModeData.CurrentMode ==
    GameModeData.GameMode.TimeAttack &&
    ghostPlayer != null
)
        {
            ghostPlayer.StopPlayback();
        }


        // =====================================
        // TIME ATTACK
        // =====================================
        if (GameModeData.CurrentMode ==
            GameModeData.GameMode.TimeAttack)
        {
            // =================================
            // GAME OVER SE
            // 80% 通常
            // 20% レア
            // =================================
            if (gameOverAudioSource != null)
            {
                AudioClip soundToPlay;

                if (Random.value < 0.2f)
                {
                    soundToPlay =
                        rareGameOverSound;
                }
                else
                {
                    soundToPlay =
                        normalGameOverSound;
                }


                if (soundToPlay != null)
                {
                    gameOverAudioSource.PlayOneShot(
                        soundToPlay,
                        gameOverVolume
                    );
                }
            }


            ShowTimeAttackGameOver();
        }

        // =====================================
        // ENDLESS
        // =====================================
        else
        {
            // GAME OVER音は鳴らさない
            // ResultPanelAnimation側のSEだけ鳴る
            ShowEndlessResult();
        }
    }


    private void ShowTimeAttackGameOver()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        // ★ゲーム中UIを消す
        if (gameplayUI != null)
            gameplayUI.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);


        if (gameOverResultText != null)
        {
            gameOverResultText.text =
                stairManager.StairCount +
                " / " +
                timeAttackGoal;
        }
    }


    private void ShowEndlessResult()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;


        if (gameplayUI != null)
        {
            gameplayUI.SetActive(false);
        }


        int score =
            stairManager.StairCount;


        // ランキング登録
        RankingData.AddEndless(score);


        int best =
            PlayerPrefs.GetInt(
                "EndlessBest",
                0
            );


        bool isNewRecord =
            score > best;


        // =====================================
        // NEW RECORD保存
        // =====================================
        if (isNewRecord)
        {
            best = score;

            PlayerPrefs.SetInt(
                "EndlessBest",
                best
            );

            PlayerPrefs.Save();
        }


        // =====================================
        // リザルト演出へ
        // =====================================
        StartCoroutine(
            ShowEndlessResultSequence(
                score,
                best,
                isNewRecord
            )
        );
    }


    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }


    public void BackToTitle()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("UpStairsTitle");
    }
}

