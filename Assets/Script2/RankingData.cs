using System;
using System.Collections.Generic;
using UnityEngine;

public static class RankingData
{
    private const string TimeAttackKey = "TimeAttackRanking";
    private const string EndlessKey = "EndlessRanking";

    private const int MaxRankingCount = 18;


    // ==========================================
    // ListをJsonで保存するためのクラス
    // ==========================================

    [Serializable]
    private class FloatRankingData
    {
        public List<float> values = new List<float>();
    }

    [Serializable]
    private class IntRankingData
    {
        public List<int> values = new List<int>();
    }


    // ==========================================
    // TIME ATTACKの記録を追加
    // ==========================================

    public static void AddTimeAttack(float time)
    {
        List<float> ranking = GetTimeAttackRanking();

        ranking.Add(time);

        // 小さいタイムが上
        ranking.Sort();

        // 14件より多ければ削除
        if (ranking.Count > MaxRankingCount)
        {
            ranking.RemoveRange(
                MaxRankingCount,
                ranking.Count - MaxRankingCount
            );
        }

        FloatRankingData data = new FloatRankingData();
        data.values = ranking;

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(
            TimeAttackKey,
            json
        );

        PlayerPrefs.Save();
    }


    // ==========================================
    // ENDLESSの記録を追加
    // ==========================================

    public static void AddEndless(int score)
    {
        List<int> ranking = GetEndlessRanking();

        ranking.Add(score);

        // 大きいスコアが上
        ranking.Sort((a, b) => b.CompareTo(a));

        if (ranking.Count > MaxRankingCount)
        {
            ranking.RemoveRange(
                MaxRankingCount,
                ranking.Count - MaxRankingCount
            );
        }

        IntRankingData data = new IntRankingData();
        data.values = ranking;

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(
            EndlessKey,
            json
        );

        PlayerPrefs.Save();
    }


    // ==========================================
    // TIME ATTACKランキング取得
    // ==========================================

    public static List<float> GetTimeAttackRanking()
    {
        if (!PlayerPrefs.HasKey(TimeAttackKey))
        {
            return new List<float>();
        }

        string json =
            PlayerPrefs.GetString(TimeAttackKey);

        FloatRankingData data =
            JsonUtility.FromJson<FloatRankingData>(json);

        if (data == null || data.values == null)
        {
            return new List<float>();
        }

        return data.values;
    }


    // ==========================================
    // ENDLESSランキング取得
    // ==========================================

    public static List<int> GetEndlessRanking()
    {
        if (!PlayerPrefs.HasKey(EndlessKey))
        {
            return new List<int>();
        }

        string json =
            PlayerPrefs.GetString(EndlessKey);

        IntRankingData data =
            JsonUtility.FromJson<IntRankingData>(json);

        if (data == null || data.values == null)
        {
            return new List<int>();
        }

        return data.values;
    }


    // ==========================================
    // ランキング全削除
    // デバッグ用
    // ==========================================

    public static void ResetRanking()
    {
        PlayerPrefs.DeleteKey(TimeAttackKey);
        PlayerPrefs.DeleteKey(EndlessKey);

        PlayerPrefs.Save();
    }
}