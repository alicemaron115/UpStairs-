using UnityEngine;

public class StairAura : MonoBehaviour
{
    [Header("オーラ")]
    [SerializeField] private ParticleSystem auraParticle;

    public void PlayAura()
    {
        if (auraParticle == null)
            return;

        // 連続で呼ばれても最初から再生
        auraParticle.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        auraParticle.Play();
    }
}