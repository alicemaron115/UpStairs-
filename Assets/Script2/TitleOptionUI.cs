using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class TitleOptionUI : MonoBehaviour
{
    [Header("オプションパネル")]
    [SerializeField] private GameObject optionPanel;


    [Header("タイトル側のボタン")]
    [SerializeField] private CanvasGroup titleButtonsGroup;

    // OPTIONを開いた時に最初に選択するUI
    // BGMSliderがおすすめ
    [SerializeField] private GameObject optionFirstSelected;

    // OPTIONを閉じた時に選択を戻すボタン
    [SerializeField] private GameObject optionButton;


    [Header("アニメーション")]
    [SerializeField] private float animationTime = 0.25f;


    private Vector3 originalScale;
    private Coroutine animationCoroutine;


    private void Start()
    {
        if (optionPanel != null)
        {
            // Inspectorで設定している本来のサイズを保存
            originalScale =
                optionPanel.transform.localScale;

            // 最初は小さくして非表示
            optionPanel.transform.localScale =
                Vector3.zero;

            optionPanel.SetActive(false);
        }
    }


    // =========================================
    // OPTIONを開く
    // =========================================

    public void OpenOption()
    {
        if (optionPanel == null)
            return;


        // =====================================
        // タイトル側のボタンを操作不能にする
        // =====================================

        if (titleButtonsGroup != null)
        {
            titleButtonsGroup.interactable = false;
            titleButtonsGroup.blocksRaycasts = false;
        }


        // OPTION表示
        optionPanel.SetActive(true);


        // =====================================
        // OPTION内へ選択を移す
        // =====================================

        if (EventSystem.current != null)
        {
            // 一度タイトル側の選択を解除
            EventSystem.current.SetSelectedGameObject(null);

            // BGMSliderなどを選択
            if (optionFirstSelected != null)
            {
                EventSystem.current.SetSelectedGameObject(
                    optionFirstSelected
                );
            }
        }


        // 前のアニメーションが動いていたら停止
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }


        // 拡大アニメーション
        animationCoroutine =
            StartCoroutine(
                ScalePanel(
                    optionPanel.transform.localScale,
                    originalScale,
                    false
                )
            );
    }


    // =========================================
    // OPTIONを閉じる
    // =========================================

    public void CloseOption()
    {
        if (optionPanel == null)
            return;


        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }


        // OPTION側の現在選択を解除
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }


        // 縮小アニメーション
        animationCoroutine =
            StartCoroutine(
                ScalePanel(
                    optionPanel.transform.localScale,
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
                time / animationTime;


            // なめらかにする
            t = Mathf.SmoothStep(
                0f,
                1f,
                t
            );


            optionPanel.transform.localScale =
                Vector3.Lerp(
                    startScale,
                    endScale,
                    t
                );


            yield return null;
        }


        // 最終サイズ
        optionPanel.transform.localScale =
            endScale;


        // =====================================
        // 閉じる処理
        // =====================================

        if (hideAfterAnimation)
        {
            optionPanel.SetActive(false);


            // タイトルボタンを復活
            if (titleButtonsGroup != null)
            {
                titleButtonsGroup.interactable = true;
                titleButtonsGroup.blocksRaycasts = true;
            }


            // OPTIONボタンへ選択を戻す
            if (EventSystem.current != null &&
                optionButton != null)
            {
                EventSystem.current.SetSelectedGameObject(
                    optionButton
                );
            }
        }


        animationCoroutine = null;
    }
}