
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    private float offsetY;

    void Start()
    {
        offsetY = transform.position.y - target.position.y;
    }

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 newPosition = transform.position;

            newPosition.y = target.position.y + offsetY;

            transform.position = newPosition;
        }
    }
}
