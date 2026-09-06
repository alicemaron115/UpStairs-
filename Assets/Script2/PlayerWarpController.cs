using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerWarpController : MonoBehaviour
{
    [Header("階段")]
    [SerializeField] private StairManager stairManager;

    [Header("Rigidbody")]
    [SerializeField] private Rigidbody rb;

    [Header("Collider")]
    [SerializeField] private Collider playerCollider;

    [Header("ミス演出")]
    [SerializeField] private float missMoveTime = 0.15f;
    [SerializeField] private float stopTime = 0.35f;
    [SerializeField] private float playerHeightOffset = 1.2f;

    [Header("ENDLESS用 1段ごとの制限時間")]

    [SerializeField] private float normalTimeLimit = 3f;

    [SerializeField] private float timeLimit100 = 2f;

    [SerializeField] private float timeLimit300 = 1.2f;

    [Header("ENDLESS用 タイマーゲージ")]
    [SerializeField] private GameObject timerGaugeObject;
    [SerializeField] private Slider timerGauge;
    [SerializeField] private Image timerFill;
    [SerializeField] private Gradient timerGradient;
    [Header("Game Manager")]
    [SerializeField] private GameManager gameManager;
    private float remainingTime;
    private float currentTimeLimit;

    [SerializeField] private Transform robotVisual;

    [Header("登る効果音")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip stepSound;

    [SerializeField] private float stepVolume = 0.7f;

    private bool canInput = true;
    private bool isFalling = false;

    // ENDLESSかどうか
    private bool IsEndless =>
        GameModeData.CurrentMode == GameModeData.GameMode.Endless;

    private void Start()
    {
        rb.isKinematic = true;
        rb.useGravity = true;

        // ENDLESSだけタイマーを表示
        if (timerGaugeObject != null)
        {
            timerGaugeObject.SetActive(IsEndless);
        }

        if (IsEndless)
        {
            ResetTimer();
        }
    }

    private void Update()
    {
        if (!canInput)
            return;

        // =========================
        // ENDLESSだけタイマー処理
        // =========================

        if (IsEndless)
        {
            UpdateEndlessTimer();

            if (remainingTime <= 0f)
            {
                StartCoroutine(TimeUpFall());
                return;
            }
        }

        if (Keyboard.current == null)
            return;


        // =========================
        // Aキー または Fキー → 左
        // =========================

        if (
            Keyboard.current.aKey.wasPressedThisFrame ||
            Keyboard.current.fKey.wasPressedThisFrame
        )
        {
            robotVisual.localScale =
                new Vector3(
                    Mathf.Abs(robotVisual.localScale.x),
                    robotVisual.localScale.y,
                    robotVisual.localScale.z
                );

            bool success =
                stairManager.MoveLeft();

            if (success)
            {
                OnCorrect();
            }
            else
            {
                StartCoroutine(
                    MissMove(-1)
                );
            }
        }


        // =========================
        // Dキー または Jキー → 右
        // =========================

        else if (
            Keyboard.current.dKey.wasPressedThisFrame ||
            Keyboard.current.jKey.wasPressedThisFrame
        )
        {
            robotVisual.localScale =
                new Vector3(
                    -Mathf.Abs(robotVisual.localScale.x),
                    robotVisual.localScale.y,
                    robotVisual.localScale.z
                );

            bool success =
                stairManager.MoveRight();

            if (success)
            {
                OnCorrect();
            }
            else
            {
                StartCoroutine(
                    MissMove(1)
                );
            }
        }

     
    }

    // =====================================
    // 正解した時
    // =====================================

    private void OnCorrect()
    {
        PlayStepSound();

        if (IsEndless)
        {
            ResetTimer();
        }
    }

    private void PlayStepSound()
    {
        if (audioSource == null || stepSound == null)
            return;

        audioSource.pitch =
            Random.Range(0.95f, 1.05f);

        audioSource.PlayOneShot(
            stepSound,
            stepVolume
        );
    }
    // =====================================
    // ENDLESSタイマー
    // =====================================

    private void UpdateEndlessTimer()
    {
        remainingTime -= Time.deltaTime;

        if (remainingTime < 0f)
        {
            remainingTime = 0f;
        }

        UpdateTimerUI();
    }
    // =====================================
    // 現在の段数に応じた制限時間
    // =====================================

    private float GetCurrentTimeLimit()
    {
        int stairCount =
            stairManager.StairCount;


        // 300段目以降
        if (stairCount >= 300)
        {
            return timeLimit300;
        }


        // 100～299段
        if (stairCount >= 100)
        {
            return timeLimit100;
        }


        // 0～99段
        return normalTimeLimit;
    }
    private void ResetTimer()
    {
        // 現在の段数に応じて
        // 制限時間を変更
        currentTimeLimit =
            GetCurrentTimeLimit();


        remainingTime =
            currentTimeLimit;


        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        float ratio = 0f;


        if (currentTimeLimit > 0f)
        {
            ratio =
                remainingTime /
                currentTimeLimit;
        }


        ratio =
            Mathf.Clamp01(ratio);


        if (timerGauge != null)
        {
            timerGauge.value =
                ratio;
        }


        if (timerFill != null)
        {
            timerFill.color =
                timerGradient.Evaluate(
                    ratio
                );
        }
    }

    // =====================================
    // 不正解
    // =====================================

    private IEnumerator MissMove(int direction)
    {
        if (isFalling)
            yield break;

        isFalling = true;
        canInput = false;

        rb.isKinematic = true;

        Vector3 startPosition = transform.position;

        Vector3 missPosition =
            stairManager.GetMissPosition(direction);

        Vector3 targetPosition = new Vector3(
            missPosition.x,
            missPosition.y + playerHeightOffset,
            missPosition.z
        );

        float timer = 0f;

        while (timer < missMoveTime)
        {
            timer += Time.deltaTime;

            float t = timer / missMoveTime;

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        transform.position = targetPosition;

        // 一瞬停止
        yield return new WaitForSeconds(stopTime);

        StartFalling();
    }

    // =====================================
    // ENDLESSで時間切れ
    // =====================================

    private IEnumerator TimeUpFall()
    {
        if (isFalling)
            yield break;

        isFalling = true;
        canInput = false;

        // 少しだけ「時間切れ」を見せる
        yield return new WaitForSeconds(0.25f);

        StartFalling();
    }

    // =====================================
    // 真下へ落下
    // =====================================

    private void StartFalling()
    {
        // ColliderはOFFにしない！
        // 地面と衝突するために残しておく

        rb.isKinematic = false;
        rb.useGravity = true;

        // 真下に落とす
        rb.constraints =
            RigidbodyConstraints.FreezePositionX |
            RigidbodyConstraints.FreezePositionZ |
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationY |
            RigidbodyConstraints.FreezeRotationZ;

        // 速度リセット
        rb.linearVelocity = Vector3.zero;
    }

    public void DisableInput()
    {
        canInput = false;
    }

    public void EnableInput()
    {
        if (!isFalling)
        {
            canInput = true;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        // 落下中じゃなければ何もしない
        if (!isFalling)
            return;

        // 地面に着地した
        if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("地面に着地 → GAME OVER");

            if (gameManager != null)
            {
                gameManager.GameOver();
            }
        }
    }
    
}
