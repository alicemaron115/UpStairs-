using UnityEngine;

public class GameBGMManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("TIME ATTACK")]
    [SerializeField] private AudioClip timeAttackBGM;

    [Header("ENDLESS")]
    [SerializeField] private AudioClip endlessBGM;

    private void Start()
    {
        if (GameModeData.CurrentMode ==
            GameModeData.GameMode.TimeAttack)
        {
            audioSource.clip = timeAttackBGM;
        }
        else
        {
            audioSource.clip = endlessBGM;
        }

        audioSource.loop = true;

        audioSource.Play();
    }
}