using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneMoveTitle : MonoBehaviour
{
    private Button buttonn;
    [SerializeField] private GameObject soundPrefab;
    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        buttonn = GetComponent<Button>();
        buttonn.onClick.AddListener(SceneMove);
    }

    private void SceneMove()
    {
        Instantiate(soundPrefab);
        SceneManager.LoadScene("AimLab");
        float finalScore = TargetShooter1.instance._score;
        finalScore = 0f;
        Rankkk();
    }
    void Rankkk()
    {
       
            //PlayerPrefs.DeleteAll();
            //PlayerPrefs.Save();
            // 初期のランキングの出力
            RankingLoad("testRanking");

            // ランキング更新
            RankingUpdate("testRanking", 1000);

            // 更新後のランキングの出力
            RankingLoad("testRanking");
        

        // =============================================
        // ランキング処理に関わるメソッド
        // =============================================

        // ランキング更新メソッド
        void RankingUpdate(string rankingKey, int newScore)
        {
            // rankingText にランキングデータを代入する
            // 今回は初期値として "500,400,300,200,100" を代入する
            string rankingText = PlayerPrefs.GetString(rankingKey, "10,20,30,40,50,60,70,80,90");

            // splitメソッドを使い、"," で区切られている値を rankingArr 配列に代入する
            // rankingArrの中身：["500","400","300","200","100"]
            string[] rankingTextArr = rankingText.Split(",");

            // ランキングの人数を topNScores に代入する
            int topNScores = rankingTextArr.Length;

            // ランキングより 1 大きいランキング配列を作成する
            // サイズが 1 大きいランキングを作る理由は後述
            int[] rankingIntArr = new int[topNScores + 1];

            // rankingIntArr 配列に int 変換したスコアを代入する
            for (int i = 0; i < topNScores; i++)
            {
                rankingIntArr[i] = int.Parse(rankingTextArr[i]);
            }
            int finalScore = (int)TargetShooter1.instance._score;
            string _finalScore = finalScore.ToString();
            // rankingIntArrの一番後ろに新しいスコアを代入する
            rankingIntArr[topNScores] = finalScore;

            // rankingIntArrを昇順ソート
            Array.Sort(rankingIntArr);
            // rankingIntArrの順序を反転させる (降順のランキングを作る場合は Array.Reverse(); は不要)
            Array.Reverse(rankingIntArr);

            // 保存用のランキングテキストの初期化
            string uploadRankingText = "";

            for (int i = 0; i < topNScores; i++)
            {
                // rankingIntArr配列を保存用のテキストに代入していく（最後だけ , を外す）
                if (i < topNScores - 1)
                {
                    uploadRankingText += rankingIntArr[i].ToString() + ",";
                }
                else
                {
                    uploadRankingText += rankingIntArr[i].ToString();
                }
            }

            // ランキングの保存
            PlayerPrefs.SetString(rankingKey, uploadRankingText);

            return;
        }

        // ランキング取得メソッド
        void RankingLoad(string rankingKey)
        {
            // rankingText にランキングデータを代入する
            // 今回は初期値として "500,400,300,200,100" を代入する
            string rankingText = PlayerPrefs.GetString(rankingKey, "10,20,30,40,50,60,70,80,90");

            // splitメソッドを使い、"," で区切られている値を rankingArr 配列に代入する
            // rankingArrの中身：["500","400","300","200","100"]
            string[] rankingTextArr = rankingText.Split(",");
            var sorted = rankingTextArr;
            // ランキングの人数を topNScores に代入する
            int topNScores = rankingTextArr.Length;


            // ランキングを出力する（今回は Debug.Log(); で仮出力）




            return;
        }
    }
}