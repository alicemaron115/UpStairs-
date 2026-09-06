using System.Collections.Generic;
using UnityEngine;

public class GhostRecorder : MonoBehaviour
{
    private List<GhostStepData> steps =
        new List<GhostStepData>();


    // =========================================
    // 記録開始
    // =========================================

    public void BeginRecording()
    {
        steps.Clear();


        // スタート地点
        // 0段目 / 0秒
        steps.Add(
            new GhostStepData(
                0,
                0f
            )
        );
    }


    // =========================================
    // 1段登った
    // =========================================

    public void RecordStep(
        int stairNumber,
        float time)
    {
        // 同じ段を二重登録しない
        if (steps.Count > 0)
        {
            GhostStepData last =
                steps[steps.Count - 1];


            if (last.stairNumber ==
                stairNumber)
            {
                return;
            }
        }


        steps.Add(
            new GhostStepData(
                stairNumber,
                time
            )
        );
    }


    // =========================================
    // 保存用データを作る
    // =========================================

    public TimeAttackGhostData CreateData(
        float bestTime)
    {
        TimeAttackGhostData data =
            new TimeAttackGhostData();


        data.bestTime =
            bestTime;


        data.steps =
            new List<GhostStepData>(
                steps
            );


        return data;
    }
}