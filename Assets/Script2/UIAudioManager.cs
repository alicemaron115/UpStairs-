using UnityEngine;

public class UIAudioManager : MonoBehaviour
{
    public static UIAudioManager Instance { get; private set; }

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    [Header("SE")]
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float hoverVolume = 0.4f;

    [Range(0f, 1f)]
    [SerializeField] private float clickVolume = 0.7f;


    private void Awake()
    {
        // 2個以上作られないようにする
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // シーンを移動しても残したいならON
        DontDestroyOnLoad(gameObject);
    }


    // =========================
    // Hover
    // =========================
    public void PlayHover()
    {
        if (audioSource == null || hoverSound == null)
            return;

        audioSource.PlayOneShot(
            hoverSound,
            hoverVolume
        );
    }


    // =========================
    // Click
    // =========================
    public void PlayClick()
    {
        if (audioSource == null || clickSound == null)
            return;

        audioSource.PlayOneShot(
            clickSound,
            clickVolume
        );
    }
}