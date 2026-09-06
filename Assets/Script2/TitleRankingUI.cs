using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TitleRankingUI : MonoBehaviour
{
    [Header("ランキングパネル")]
    [SerializeField] private GameObject rankingPanel;

    [Header("パネルアニメーション")]
    [SerializeField] private float animationTime = 0.25f;


    [Header("TIME ATTACK")]
    [SerializeField] private TextMeshProUGUI timeAttackLeftText;
    [SerializeField] private TextMeshProUGUI timeAttackRightText;


    [Header("ENDLESS")]
    [SerializeField] private TextMeshProUGUI endlessLeftText;
    [SerializeField] private TextMeshProUGUI endlessRightText;
    
    [SerializeField] private CanvasGroup titleButtonsGroup;
    [SerializeField] private GameObject rankingFirstSelected;

    [SerializeField] private GameObject rankingButton;

    // 1列に表示する数
    private const int RowsPerColumn = 9;

    // 最大表示数
    private const int MaxRankingCount = 18;


    // パネル本来の大きさ
    private Vector3 originalScale;

    // 現在動いているアニメーション
    private Coroutine animationCoroutine;


    private void Start()
    {
        if (rankingPanel != null)
        {
            // Inspectorで設定してあるScaleを保存
            originalScale = rankingPanel.transform.localScale;

            // 最初は小さくして非表示
            rankingPanel.transform.localScale = Vector3.zero;
            rankingPanel.SetActive(false);
        }
    }


    // =========================================
    // ランキングを開く
    // =========================================

    public void OpenRanking()
    {
        UpdateRanking();

        if (rankingPanel == null)
            return;


        // 先に表示する
        rankingPanel.SetActive(true);


        // 前のアニメーションが動いていたら止める
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }


        // 現在の大きさから元の大きさまで拡大
        animationCoroutine = StartCoroutine(
            ScalePanel(
                rankingPanel.transform.localScale,
                originalScale,
                false
            )
        );
      
        if (rankingPanel == null)
            return;

        // タイトル側の操作を止める
        if (titleButtonsGroup != null)
        {
            titleButtonsGroup.interactable = false;
            titleButtonsGroup.blocksRaycasts = false;
        }

      
        // ランキング側の最初のボタンを選択
        if (EventSystem.current != null &&
            rankingFirstSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(
                rankingFirstSelected
            );
        }
    }


    // =========================================
    // ランキングを閉じる
    // =========================================

    public void CloseRanking()
    {
        if (rankingPanel == null)
            return;


        // 前のアニメーションが動いていたら止める
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }


        // 現在の大きさから0まで縮小
        animationCoroutine = StartCoroutine(
            ScalePanel(
                rankingPanel.transform.localScale,
                Vector3.zero,
                true
            )
        );


        if (titleButtonsGroup != null)
        {
            titleButtonsGroup.interactable = true;
            titleButtonsGroup.blocksRaycasts = true;
        }
        
        if (EventSystem.current != null &&
    rankingButton != null)
        {
            EventSystem.current.SetSelectedGameObject(
                rankingButton
            );
        }
    }
    // =========================================
    // 順位によって色を付ける
    // =========================================

    private string GetRankingColor(int rank, string text)
    {
        switch (rank)
        {
            case 1:
                return "<color=#FFD84A>" + text + "</color>";

            case 2:
                return "<color=#6495ED>" + text + "</color>";

            case 3:
                return "<color=#E89958>" + text + "</color>";

            default:
                // 4位以下は通常色
                return text;
        }
    }

    // =========================================
    // 拡大・縮小アニメーション
    // =========================================

    private IEnumerator ScalePanel(
        Vector3 startScale,
        Vector3 endScale,
        bool hideAfterAnimation)
    {
        float time = 0f;


        while (time < animationTime)
        {
            time += Time.unscaledDeltaTime;

            float t = time / animationTime;

            // 動きを滑らかにする
            t = Mathf.SmoothStep(0f, 1f, t);


            rankingPanel.transform.localScale =
                Vector3.Lerp(
                    startScale,
                    endScale,
                    t
                );


            yield return null;
        }


        // 最後に確実に目的のサイズにする
        rankingPanel.transform.localScale = endScale;


        // 閉じる場合だけ最後に非表示
        if (hideAfterAnimation)
        {
            rankingPanel.SetActive(false);
        }


        animationCoroutine = null;
    }


    // =========================================
    // ランキング表示更新
    // =========================================

    private void UpdateRanking()
    {
        UpdateTimeAttackRanking();
        UpdateEndlessRanking();
    }


    // =========================================
    // TIME ATTACK
    // =========================================

    private void UpdateTimeAttackRanking()
    {
        if (timeAttackLeftText == null ||
            timeAttackRightText == null)
        {
            return;
        }


        List<float> ranking =
            RankingData.GetTimeAttackRanking();


        StringBuilder leftText =
            new StringBuilder();

        StringBuilder rightText =
            new StringBuilder();


        // 記録なし
        if (ranking.Count == 0)
        {
            timeAttackLeftText.text =
                "NO RECORD";

            timeAttackRightText.text =
                "";

            return;
        }


        int count =
            Mathf.Min(
                ranking.Count,
                MaxRankingCount
            );


        for (int i = 0; i < count; i++)
        {
            int rank = i + 1;

            string line =
                rank +
                ".   " +
                ranking[i].ToString("F2") +
                " sec";

            line = GetRankingColor(rank, line);


            // 1～9位
            if (i < RowsPerColumn)
            {
                leftText.Append(line);

                if (i <
                    Mathf.Min(
                        count,
                        RowsPerColumn
                    ) - 1)
                {
                    leftText.AppendLine();
                }
            }

            // 10～18位
            else
            {
                rightText.Append(line);

                if (i < count - 1)
                {
                    rightText.AppendLine();
                }
            }
        }


        timeAttackLeftText.text =
            leftText.ToString();

        timeAttackRightText.text =
            rightText.ToString();
    }


    // =========================================
    // ENDLESS
    // =========================================

    private void UpdateEndlessRanking()
    {
        if (endlessLeftText == null ||
            endlessRightText == null)
        {
            return;
        }


        List<int> ranking =
            RankingData.GetEndlessRanking();


        StringBuilder leftText =
            new StringBuilder();

        StringBuilder rightText =
            new StringBuilder();


        // 記録なし
        if (ranking.Count == 0)
        {
            endlessLeftText.text =
                "NO RECORD";

            endlessRightText.text =
                "";

            return;
        }


        int count =
            Mathf.Min(
                ranking.Count,
                MaxRankingCount
            );


        for (int i = 0; i < count; i++)
        {
            int rank = i + 1;

            string line =
                rank +
                ".   " +
                ranking[i];

            line = GetRankingColor(rank, line);


            // 1～9位
            if (i < RowsPerColumn)
            {
                leftText.Append(line);

                if (i <
                    Mathf.Min(
                        count,
                        RowsPerColumn
                    ) - 1)
                {
                    leftText.AppendLine();
                }
            }

            // 10～18位
            else
            {
                rightText.Append(line);

                if (i < count - 1)
                {
                    rightText.AppendLine();
                }
            }
        }


        endlessLeftText.text =
            leftText.ToString();

        endlessRightText.text =
            rightText.ToString();
    }
    // =========================================
    // ランキングリセット
    // =========================================

    public void ResetRanking()
    {
        // ランキングデータ削除
        RankingData.ResetRanking();


        // TIME ATTACK ベスト削除
        PlayerPrefs.DeleteKey(
            "TimeAttackBest"
        );


        // ENDLESS ベスト削除
        PlayerPrefs.DeleteKey(
            "EndlessBest"
        );


        // ゴーストデータも削除
        TimeAttackGhostSave.DeleteData();


        PlayerPrefs.Save();


        // =====================================
        // ランキング表示を更新
        // =====================================
        UpdateRanking();


        Debug.Log(
            "ランキングをリセットしました"
        );
    }
}