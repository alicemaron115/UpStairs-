using UnityEngine;

public class BGMer : MonoBehaviour
{
    public AudioSource audioSource;

    void Start()
    {
        // 1分30秒（90秒）の位置から再生を開始する
        audioSource.time = 26.0f;
        audioSource.Play();
    }
}