using System.Collections.Generic;
using UnityEngine;

public class StairManager : MonoBehaviour
{
    [Header("足場")]
    [SerializeField] private GameObject stairPrefab;

    [Header("ENDLESS 100段目以降")]
    [SerializeField] private GameObject endless100StairPrefab;

    [Header("ENDLESS 300段目以降")]
    [SerializeField] private GameObject endless300StairPrefab;


    [Header("TIME ATTACK")]
    [SerializeField] private int timeAttackMaxStair = 50;


    [Header("プレイヤー")]
    [SerializeField] private Transform player;


    [Header("足場の間隔")]
    [SerializeField] private float horizontalDistance = 4f;
    [SerializeField] private float verticalDistance = 2f;


    [Header("プレイヤーの高さ")]
    [SerializeField] private float playerHeightOffset = 1.2f;


    [Header("先に表示しておく段数")]
    [SerializeField] private int visiblePlatformCount = 8;


    [Header("後ろに残す段数")]
    [SerializeField] private int keepOldPlatformCount = 3;


    [Header("camera")]
    [SerializeField] private CameraFollow cameraController;


    // =========================================
    // 実際に生成されている足場
    // =========================================

    private List<GameObject> platforms =
        new List<GameObject>();


    // =========================================
    // TIME ATTACK用
    //
    // 今回の50段分の座標
    // 0番 = スタート地点
    // 1番 = 1段目
    // ...
    // 50番 = 50段目
    // =========================================

    private List<Vector3> timeAttackRoutePositions =
        new List<Vector3>();


    // 現在プレイヤーがいる
    // platforms内の番号
    private int currentPlatformIndex = 0;


    // プレイヤーが実際に登った段数
    private int stairCount = 0;


    // 今まで生成した段数
    private int generatedStairCount = 0;


    // 次の足場が右か左か
    private bool nextIsRight;


    public int StairCount =>
        stairCount;


    // =========================================
    // 現在の高さ
    // =========================================

    public float CurrentPlatformY
    {
        get
        {
            if (platforms == null ||
                platforms.Count == 0 ||
                currentPlatformIndex >=
                platforms.Count ||
                platforms[
                    currentPlatformIndex
                ] == null)
            {
                return 0f;
            }


            return platforms[
                    currentPlatformIndex
                ]
                .transform.position.y;
        }
    }


    // =========================================
    // Start
    // =========================================

    private void Start()
    {
        // =====================================
        // TIME ATTACKなら
        // 今回のルート50段分を先に計算
        // =====================================

        if (
            GameModeData.CurrentMode ==
            GameModeData.GameMode.TimeAttack
        )
        {
            GenerateTimeAttackRoute();
        }


        CreateStartPlatform();


        // =====================================
        // 実体の足場は8段程度先まで
        // =====================================

        while (
            platforms.Count <
            visiblePlatformCount + 1
        )
        {
            if (!CreateNextPlatform())
            {
                break;
            }
        }


        UpdateNextDirection();
    }


    // =========================================
    // TIME ATTACK
    // 今回のランダムルートを作る
    // =========================================

    private void GenerateTimeAttackRoute()
    {
        timeAttackRoutePositions.Clear();


        Vector3 position =
            Vector3.zero;


        // 0段目
        timeAttackRoutePositions.Add(
            position
        );


        // 1～50段
        for (
            int stair = 1;
            stair <= timeAttackMaxStair;
            stair++
        )
        {
            bool isRight =
                Random.value > 0.5f;


            float x =
                isRight
                ? horizontalDistance
                : -horizontalDistance;


            position +=
                new Vector3(
                    x,
                    verticalDistance,
                    0f
                );


            timeAttackRoutePositions.Add(
                position
            );
        }
    }


    // =========================================
    // ゴースト用
    //
    // 今回のルートの指定段数の
    // プレイヤー位置を取得
    // =========================================

    public bool TryGetTimeAttackGhostPosition(
        int stairNumber,
        out Vector3 position)
    {
        position =
            Vector3.zero;


        if (
            GameModeData.CurrentMode !=
            GameModeData.GameMode.TimeAttack
        )
        {
            return false;
        }


        if (
            stairNumber < 0 ||
            stairNumber >=
            timeAttackRoutePositions.Count
        )
        {
            return false;
        }


        Vector3 platformPosition =
            timeAttackRoutePositions[
                stairNumber
            ];


        position =
            new Vector3(
                platformPosition.x,
                platformPosition.y +
                playerHeightOffset,
                platformPosition.z
            );


        return true;
    }


    // =========================================
    // 最初の足場
    // =========================================

    private void CreateStartPlatform()
    {
        Vector3 startPosition =
            Vector3.zero;


        GameObject platform =
            Instantiate(
                stairPrefab,
                startPosition,
                Quaternion.identity
            );


        platforms.Add(
            platform
        );


        player.position =
            new Vector3(
                startPosition.x,
                startPosition.y +
                playerHeightOffset,
                startPosition.z
            );
    }


    // =========================================
    // 次の足場を1個生成
    // =========================================

    private bool CreateNextPlatform()
    {
        // =====================================
        // TIME ATTACK
        // 50段より先を作らない
        // =====================================

        if (
            GameModeData.CurrentMode ==
            GameModeData.GameMode.TimeAttack &&
            generatedStairCount >=
            timeAttackMaxStair
        )
        {
            return false;
        }


        // 次は何段目？
        int nextStairNumber =
            generatedStairCount + 1;


        Vector3 newPosition;


        // =====================================
        // TIME ATTACK
        // あらかじめ決めた今回のルートを使う
        // =====================================

        if (
            GameModeData.CurrentMode ==
            GameModeData.GameMode.TimeAttack
        )
        {
            if (
                nextStairNumber >=
                timeAttackRoutePositions.Count
            )
            {
                return false;
            }


            newPosition =
                timeAttackRoutePositions[
                    nextStairNumber
                ];
        }

        // =====================================
        // ENDLESS
        // 今まで通りその場でランダム
        // =====================================
        else
        {
            GameObject lastPlatform =
                platforms[
                    platforms.Count - 1
                ];


            Vector3 lastPosition =
                lastPlatform
                    .transform.position;


            bool isRight =
                Random.value > 0.5f;


            float x =
                isRight
                ? horizontalDistance
                : -horizontalDistance;


            newPosition =
                lastPosition +
                new Vector3(
                    x,
                    verticalDistance,
                    0f
                );
        }


        // =====================================
        // Prefab選択
        // =====================================

        GameObject prefab =
            GetStairPrefab(
                nextStairNumber
            );


        // =====================================
        // 生成
        // =====================================

        GameObject newPlatform =
            Instantiate(
                prefab,
                newPosition,
                Quaternion.identity
            );


        platforms.Add(
            newPlatform
        );


        generatedStairCount++;


        return true;
    }


    // =========================================
    // 段数によってPrefab変更
    // =========================================

    private GameObject GetStairPrefab(
        int stairNumber)
    {
        // TIME ATTACK
        if (
            GameModeData.CurrentMode !=
            GameModeData.GameMode.Endless
        )
        {
            return stairPrefab;
        }


        // 300段～
        if (
            stairNumber >= 300 &&
            endless300StairPrefab != null
        )
        {
            return endless300StairPrefab;
        }


        // 100～299段
        if (
            stairNumber >= 100 &&
            endless100StairPrefab != null
        )
        {
            return endless100StairPrefab;
        }


        return stairPrefab;
    }


    // =========================================
    // Aキー
    // =========================================

    public bool MoveLeft()
    {
        if (nextIsRight)
        {
            return false;
        }


        return MoveToNextPlatform();
    }


    // =========================================
    // Dキー
    // =========================================

    public bool MoveRight()
    {
        if (!nextIsRight)
        {
            return false;
        }


        return MoveToNextPlatform();
    }


    // =========================================
    // 次の足場へワープ
    // =========================================

    private bool MoveToNextPlatform()
    {
        GameObject previousPlatform =
            platforms[
                currentPlatformIndex
            ];


        int nextIndex =
            currentPlatformIndex + 1;


        // =====================================
        // 次が無ければ作る
        // =====================================

        if (nextIndex >= platforms.Count)
        {
            if (!CreateNextPlatform())
            {
                return false;
            }
        }


        GameObject nextPlatform =
            platforms[
                nextIndex
            ];


        currentPlatformIndex =
            nextIndex;


        // =====================================
        // プレイヤーワープ
        // =====================================

        Vector3 targetPosition =
            nextPlatform
                .transform.position;


        player.position =
            new Vector3(
                targetPosition.x,
                targetPosition.y +
                playerHeightOffset,
                targetPosition.z
            );


        // =====================================
        // 前の階段にAura
        // =====================================

        StairAura aura =
            previousPlatform
                .GetComponent<StairAura>();


        if (aura != null)
        {
            aura.PlayAura();
        }


        // =====================================
        // 段数アップ
        // =====================================

        stairCount++;


        // =====================================
        // 次の方向
        // =====================================

        UpdateNextDirection();


        // =====================================
        // 古い足場削除
        // =====================================

        DeleteOldPlatforms();


        // =====================================
        // 常に先を用意
        // =====================================

        while (
            platforms.Count -
            currentPlatformIndex <=
            visiblePlatformCount
        )
        {
            if (!CreateNextPlatform())
            {
                break;
            }
        }


        Debug.Log(
            "現在の段数 : " +
            stairCount
        );


        return true;
    }


    // =========================================
    // 次の方向を取得
    // =========================================

    private void UpdateNextDirection()
    {
        int nextIndex =
            currentPlatformIndex + 1;


        if (nextIndex >= platforms.Count)
        {
            if (!CreateNextPlatform())
            {
                return;
            }
        }


        if (
            currentPlatformIndex >=
            platforms.Count ||
            currentPlatformIndex + 1 >=
            platforms.Count
        )
        {
            return;
        }


        GameObject currentPlatform =
            platforms[
                currentPlatformIndex
            ];


        GameObject nextPlatform =
            platforms[
                currentPlatformIndex + 1
            ];


        float currentX =
            currentPlatform
                .transform.position.x;


        float nextX =
            nextPlatform
                .transform.position.x;


        nextIsRight =
            nextX > currentX;
    }


    // =========================================
    // 古い足場を削除
    // =========================================

    private void DeleteOldPlatforms()
    {
        while (
            currentPlatformIndex >
            keepOldPlatformCount
        )
        {
            GameObject oldPlatform =
                platforms[0];


            platforms.RemoveAt(0);

            currentPlatformIndex--;


            if (oldPlatform != null)
            {
                Destroy(
                    oldPlatform
                );
            }
        }
    }


    // =========================================
    // ミス時
    // =========================================

    public Vector3 GetMissPosition(
        int direction)
    {
        if (cameraController != null)
        {
            cameraController.smoothTime =
                0f;
        }


        Vector3 currentPosition =
            platforms[
                currentPlatformIndex
            ]
            .transform.position;


        return currentPosition +
            new Vector3(
                direction *
                horizontalDistance,

                verticalDistance,

                0f
            );
    }
}