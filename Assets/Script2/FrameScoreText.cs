using TMPro;
using UnityEngine;

public class FlameScoreText : MonoBehaviour
{
    [Header("必要なもの")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private StairManager stairManager;

    [Header("100段～")]
    [SerializeField] private float smallMoveAmount = 2.5f;
    [SerializeField] private float smallSpeed = 5f;

    [Header("300段～")]
    [SerializeField] private float bigMoveAmount = 7f;
    [SerializeField] private float bigSpeed = 10f;

    [Header("色")]
    [SerializeField] private Color normalColor = Color.white;

    [SerializeField]
    private Color level100Color =
        new Color(1f, 0.65f, 0.1f);

    [SerializeField]
    private Color level300Color =
        new Color(1f, 0.15f, 0.05f);


    private void LateUpdate()
    {
        if (scoreText == null || stairManager == null)
            return;

        // ENDLESSだけ
        if (GameModeData.CurrentMode !=
            GameModeData.GameMode.Endless)
        {
            scoreText.color = normalColor;
            return;
        }

        int score = stairManager.StairCount;


        // 0～99
        if (score < 100)
        {
            scoreText.color = normalColor;
            return;
        }


        float moveAmount;
        float speed;


        // ==========================
        // 300段～
        // ==========================

        if (score >= 300)
        {
            moveAmount = bigMoveAmount;
            speed = bigSpeed;

            float colorT =
                (Mathf.Sin(Time.unscaledTime * 6f) + 1f)
                * 0.5f;

            scoreText.color =
                Color.Lerp(
                    level100Color,
                    level300Color,
                    colorT
                );
        }

        // ==========================
        // 100～299段
        // ==========================

        else
        {
            moveAmount = smallMoveAmount;
            speed = smallSpeed;

            scoreText.color =
                level100Color;
        }


        AnimateText(
            moveAmount,
            speed
        );
    }


    private void AnimateText(
        float moveAmount,
        float speed)
    {
        // 現在の文字からメッシュを作り直す
        scoreText.ForceMeshUpdate();


        TMP_TextInfo textInfo =
            scoreText.textInfo;


        for (int i = 0;
             i < textInfo.characterCount;
             i++)
        {
            TMP_CharacterInfo charInfo =
                textInfo.characterInfo[i];


            // 空白などは無視
            if (!charInfo.isVisible)
                continue;


            int vertexIndex =
                charInfo.vertexIndex;

            int materialIndex =
                charInfo.materialReferenceIndex;


            Vector3[] vertices =
                textInfo
                .meshInfo[materialIndex]
                .vertices;


            // 文字ごとに時間をズラす
            float offset =
                i * 1.7f;


            // ==========================
            // 滑らかな炎の動き
            // ==========================

            float wave1 =
                Mathf.Sin(
                    Time.unscaledTime * speed
                    + offset
                );

            float wave2 =
                Mathf.Sin(
                    Time.unscaledTime
                    * speed
                    * 1.7f
                    + offset * 2.3f
                );


            float xMove =
                (wave1 + wave2 * 0.4f)
                * moveAmount;


            float yMove =
                Mathf.Sin(
                    Time.unscaledTime
                    * speed
                    * 1.3f
                    + offset
                )
                * moveAmount
                * 0.35f;


            // --------------------------
            // 下側の頂点
            // 少しだけ動かす
            // --------------------------

            vertices[vertexIndex + 0] +=
                new Vector3(
                    xMove * 0.15f,
                    yMove * 0.1f,
                    0f
                );

            vertices[vertexIndex + 3] +=
                new Vector3(
                    xMove * 0.15f,
                    yMove * 0.1f,
                    0f
                );


            // --------------------------
            // 上側の頂点
            // 大きく揺らす
            // --------------------------

            vertices[vertexIndex + 1] +=
                new Vector3(
                    xMove,
                    yMove,
                    0f
                );

            vertices[vertexIndex + 2] +=
                new Vector3(
                    xMove,
                    yMove,
                    0f
                );
        }


        // 変更した頂点を反映
        for (int i = 0;
             i < textInfo.meshInfo.Length;
             i++)
        {
            TMP_MeshInfo meshInfo =
                textInfo.meshInfo[i];

            meshInfo.mesh.vertices =
                meshInfo.vertices;

            scoreText.UpdateGeometry(
                meshInfo.mesh,
                i
            );
        }
    }
}