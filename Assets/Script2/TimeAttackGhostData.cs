using System;
using System.Collections.Generic;
using UnityEngine;


// =========================================
// 1段ごとのベスト走データ
// =========================================

[Serializable]
public class GhostStepData
{
    // 何段目か
    public int stairNumber;

    // その段に到達した時間
    public float time;


    public GhostStepData(
        int stairNumber,
        float time)
    {
        this.stairNumber = stairNumber;
        this.time = time;
    }
}


// =========================================
// 1プレイ分のゴーストデータ
// =========================================

[Serializable]
public class TimeAttackGhostData
{
    public float bestTime;

    public List<GhostStepData> steps =
        new List<GhostStepData>();
}


// =========================================
// 保存 / 読み込み
// =========================================

public static class TimeAttackGhostSave
{
    // 前に作った方式と混ざらないようにV2にする
    private const string DATA_KEY =
        "TimeAttackGhostData_V2";

    private const string ENABLE_KEY =
        "TimeAttackGhostEnabled";


    // =====================================
    // GHOST ON / OFF
    // =====================================

    public static bool Enabled
    {
        get
        {
            return PlayerPrefs.GetInt(
                ENABLE_KEY,
                1
            ) == 1;
        }

        set
        {
            PlayerPrefs.SetInt(
                ENABLE_KEY,
                value ? 1 : 0
            );

            PlayerPrefs.Save();
        }
    }


    // =====================================
    // データが存在するか
    // =====================================

    public static bool HasData()
    {
        return PlayerPrefs.HasKey(
            DATA_KEY
        );
    }


    // =====================================
    // 保存
    // =====================================

    public static void Save(
        TimeAttackGhostData data)
    {
        if (data == null)
            return;


        string json =
            JsonUtility.ToJson(data);


        PlayerPrefs.SetString(
            DATA_KEY,
            json
        );

        PlayerPrefs.Save();
    }


    // =====================================
    // 読み込み
    // =====================================

    public static TimeAttackGhostData Load()
    {
        if (!HasData())
            return null;


        string json =
            PlayerPrefs.GetString(
                DATA_KEY
            );


        return JsonUtility
            .FromJson<TimeAttackGhostData>(
                json
            );
    }


    // =====================================
    // ゴースト削除
    // =====================================

    public static void DeleteData()
    {
        PlayerPrefs.DeleteKey(
            DATA_KEY
        );

        PlayerPrefs.Save();
    }
}