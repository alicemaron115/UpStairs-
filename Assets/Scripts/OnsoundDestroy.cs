using UnityEngine;

public class OnsoundDestroy : MonoBehaviour
{
    readonly float destroyTime = 0.1f;
    [SerializeField] AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, audioSource.clip.length + destroyTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
