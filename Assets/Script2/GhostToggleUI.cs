using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GhostToggleUI : MonoBehaviour
{
    [Header("Toggle")]
    [SerializeField]
    private Toggle ghostToggle;

    [Header("見た目")]
    [SerializeField]
    private GhostToggleVisual ghostToggleVisual;

    [Header("状態テキスト")]
    [SerializeField]
    private TextMeshProUGUI stateText;


    private void Start()
    {
        if (ghostToggle == null)
            return;


        // =====================================
        // 保存されているON/OFFを取得
        // =====================================

        bool enabled =
            TimeAttackGhostSave.Enabled;


        // =====================================
        // Toggleへ反映
        // =====================================

        ghostToggle.SetIsOnWithoutNotify(
            enabled
        );


        // ★常に操作可能にする
        ghostToggle.interactable = true;


        // =====================================
        // 見た目を更新
        // =====================================

        if (ghostToggleVisual != null)
        {
            ghostToggleVisual.RefreshVisual();
        }


        // =====================================
        // テキスト更新
        // =====================================

        UpdateText(enabled);


        // =====================================
        // Listener登録
        // =====================================

        ghostToggle.onValueChanged
            .AddListener(
                OnGhostChanged
            );
    }


    // =========================================
    // Toggleを操作した
    // =========================================

    private void OnGhostChanged(
        bool enabled)
    {
        // ON/OFFを保存
        TimeAttackGhostSave.Enabled =
            enabled;


        // 見た目更新
        if (ghostToggleVisual != null)
        {
            ghostToggleVisual.RefreshVisual();
        }


        // テキスト更新
        UpdateText(enabled);
    }


    // =========================================
    // ON / OFF表示
    // =========================================

    private void UpdateText(
        bool enabled)
    {
        if (stateText == null)
            return;


        stateText.text =
            enabled
            ? "ON"
            : "OFF";
    }


    private void OnDestroy()
    {
        if (ghostToggle != null)
        {
            ghostToggle.onValueChanged
                .RemoveListener(
                    OnGhostChanged
                );
        }
    }
}