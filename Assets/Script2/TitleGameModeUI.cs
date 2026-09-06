using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;


public class TitleGameModeUI : MonoBehaviour
{
    [Header("GAME MODE パネル")]
    [SerializeField] private GameObject gameModePanel;

    [Header("タイトル側")]
    [SerializeField] private CanvasGroup titleButtonsGroup;

    // パネルを開いた時に最初に選択するボタン
    // 例：TimeAttackButton
    [SerializeField] private GameObject firstSelectedButton;

    // 閉じた時に戻すタイトル側のGAMEボタン
    [SerializeField] private GameObject gameButton;


    [Header("アニメーション")]
    [SerializeField] private float animationTime = 0.25f;

    private Vector3 originalScale;
    private Coroutine animationCoroutine;


    private void Start()
    {
        if (gameModePanel == null)
            return;

        // Inspectorで設定している本来のサイズ
        originalScale =
            gameModePanel.transform.localScale;

        // 最初は非表示
        gameModePanel.transform.localScale =
            Vector3.zero;

        gameModePanel.SetActive(false);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR

        // Unity Editorで再生中なら再生停止
        EditorApplication.isPlaying = false;

#else

        // ビルドしたゲームを終了
        Application.Quit();

#endif
    }
    // =========================================
    // GAME MODEを開く
    // =========================================
    public void OpenGameMode()
    {
        if (gameModePanel == null)
            return;


        // タイトル側のボタンを操作不能
        if (titleButtonsGroup != null)
        {
            titleButtonsGroup.interactable = false;
            titleButtonsGroup.blocksRaycasts = false;
        }


        gameModePanel.SetActive(true);


        // 必ず0から拡大
        gameModePanel.transform.localScale =
            Vector3.zero;


        // 選択状態をGAME MODE側へ移す
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);

            if (firstSelectedButton != null)
            {
                EventSystem.current.SetSelectedGameObject(
                    firstSelectedButton
                );
            }
        }


        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }


        animationCoroutine =
            StartCoroutine(
                ScalePanel(
                    Vector3.zero,
                    originalScale,
                    false
                )
            );
    }


    // =========================================
    // GAME MODEを閉じる
    // =========================================
    public void CloseGameMode()
    {
        if (gameModePanel == null)
            return;


        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }


        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }


        animationCoroutine =
            StartCoroutine(
                ScalePanel(
                    gameModePanel.transform.localScale,
                    Vector3.zero,
                    true
                )
            );
    }


    // =========================================
    // 拡大・縮小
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

            float t =
                Mathf.Clamp01(
                    time / animationTime
                );

            // なめらかな動き
            t = Mathf.SmoothStep(
                0f,
                1f,
                t
            );


            gameModePanel.transform.localScale =
                Vector3.Lerp(
                    startScale,
                    endScale,
                    t
                );


            yield return null;
        }


        gameModePanel.transform.localScale =
            endScale;


        // =====================================
        // 閉じ終わった
        // =====================================
        if (hideAfterAnimation)
        {
            gameModePanel.SetActive(false);


            // タイトルボタン復活
            if (titleButtonsGroup != null)
            {
                titleButtonsGroup.interactable = true;
                titleButtonsGroup.blocksRaycasts = true;
            }


            // GAMEボタンへ選択を戻す
            if (EventSystem.current != null &&
                gameButton != null)
            {
                EventSystem.current.SetSelectedGameObject(
                    gameButton
                );
            }
        }


        animationCoroutine = null;
    }
}