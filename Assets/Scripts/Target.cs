using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Target : MonoBehaviour
{
    public void Hit()
    {
        transform.position = TargetBounds.Instance.GetRandomposition();
    }
}
