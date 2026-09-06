using UnityEngine;

public class TimeAttackGhostPlayer :
    MonoBehaviour
{
    [Header("ゴースト")]
    [SerializeField]
    private GameObject ghostObject;


    [Header("階段")]
    [SerializeField]
    private StairManager stairManager;


    [Header("見た目")]
    [Range(0f, 1f)]
    [SerializeField]
    private float ghostAlpha = 0.4f;


    private TimeAttackGhostData data;

    private int nextStepIndex;

    private bool playing;


    private void Awake()
    {
        if (ghostObject != null)
        {
            SetGhostAlpha();

            ghostObject.SetActive(false);
        }
    }


    // =========================================
    // 半透明化
    // =========================================

    private void SetGhostAlpha()
    {
        SpriteRenderer[] renderers =
            ghostObject
                .GetComponentsInChildren<
                    SpriteRenderer
                >(true);


        foreach (
            SpriteRenderer renderer
            in renderers
        )
        {
            Color color =
                renderer.color;


            color.a =
                ghostAlpha;


            renderer.color =
                color;
        }
    }


    // =========================================
    // 再生開始
    // =========================================

    public void BeginPlayback()
    {
        StopPlayback();

        if (
            GameModeData.CurrentMode !=
            GameModeData.GameMode.TimeAttack
        )
        {
            return;
        }


        // GHOST OFF
        if (!TimeAttackGhostSave.Enabled)
        {
            return;
        }


        // 記録なし
        if (!TimeAttackGhostSave.HasData())
        {
            return;
        }


        if (
            ghostObject == null ||
            stairManager == null
        )
        {
            return;
        }


        data =
            TimeAttackGhostSave.Load();


        if (
            data == null ||
            data.steps == null ||
            data.steps.Count == 0
        )
        {
            return;
        }


        // =====================================
        // 今回の0段目に配置
        // =====================================

        Vector3 startPosition;


        if (
            !stairManager
                .TryGetTimeAttackGhostPosition(
                    0,
                    out startPosition
                )
        )
        {
            return;
        }


        ghostObject.transform.position =
            startPosition;


        ghostObject.SetActive(true);


        nextStepIndex =
            1;


        playing =
            true;
    }


    // =========================================
    // GameManagerのelapsedTimeを使って再生
    // =========================================

    public void UpdatePlayback(
        float elapsedTime)
    {
        if (!playing)
            return;


        if (
            data == null ||
            data.steps == null
        )
        {
            return;
        }


        // =====================================
        // 保存時刻を超えた段へ進む
        // =====================================

        while (
            nextStepIndex <
            data.steps.Count &&
            elapsedTime >=
            data.steps[
                nextStepIndex
            ].time
        )
        {
            GhostStepData step =
                data.steps[
                    nextStepIndex
                ];


            Vector3 targetPosition;


            // =================================
            // 重要
            //
            // ベスト時の位置ではなく
            // 「今回のルートの同じ段」
            // に移動
            // =================================

            if (
                stairManager
                    .TryGetTimeAttackGhostPosition(
                        step.stairNumber,
                        out targetPosition
                    )
            )
            {
                ghostObject
                    .transform.position =
                    targetPosition;
            }


            nextStepIndex++;
        }


        // =====================================
        // 50段目まで再生終了
        //
        // ゴーストはゴール位置に残す
        // =====================================

        if (
            nextStepIndex >=
            data.steps.Count
        )
        {
            playing =
                false;
        }
    }


    // =========================================
    // 停止
    // =========================================

    public void StopPlayback(
        bool hideGhost = true)
    {
        playing = false;


        data = null;


        nextStepIndex =
            0;


        if (
            hideGhost &&
            ghostObject != null
        )
        {
            ghostObject.SetActive(false);
        }
    }
}