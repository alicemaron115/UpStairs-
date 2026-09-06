using UnityEngine;

public class FallDetector : MonoBehaviour
{
    [Header("階段")]
    [SerializeField] private StairManager stairManager;

    [Header("ゲーム管理")]
    [SerializeField] private GameManager gameManager;

    [Header("何m落ちたらゲームオーバーか")]
    [SerializeField] private float fallDistance = 5f;

    private bool isDead = false;

    private void Update()
    {
        if (isDead)
            return;

        if (stairManager == null)
            return;

        float platformY = stairManager.CurrentPlatformY;

        float gameOverHeight =
            platformY - fallDistance;

        // 現在の足場より一定距離下に落ちた
        if (transform.position.y < gameOverHeight)
        {
            isDead = true;

            gameManager.GameOver();
        }
    }
}