using UnityEngine;
using UnityEngine.UI;

public class StarScroll : MonoBehaviour
{
    [Header("星のRawImage")]
    [SerializeField] private RawImage starImage;

    [Header("星が流れる速度")]
    [SerializeField]
    private Vector2 scrollSpeed =
        new Vector2(-0.02f, -0.01f);

    private Rect uvRect;

    private void Start()
    {
        uvRect = starImage.uvRect;
    }

    private void Update()
    {
        uvRect.position +=
            scrollSpeed * Time.unscaledDeltaTime;

        starImage.uvRect = uvRect;
    }
}