using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("追従する対象")]
    [SerializeField] private Transform target;

    [Header("プレイヤーからのカメラ位置")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -10f);

    [Header("追従のなめらかさ")]
    public float smoothTime = 0.25f;

    [Header("X方向も追従するか")]
    [SerializeField] private bool followX = true;

    [Header("Y方向も追従するか")]
    [SerializeField] private bool followY = true;

    private Vector3 velocity = Vector3.zero;

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = transform.position;

        if (followX)
        {
            desiredPosition.x = target.position.x + offset.x;
        }

        if (followY)
        {
            desiredPosition.y = target.position.y + offset.y;
        }

        desiredPosition.z = target.position.z + offset.z;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            smoothTime
        );
    }
}