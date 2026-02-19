using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    Transform target;

    public Vector3 offset = new Vector3(0, 5, -7);
    public float SP = 2f;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("hero");

        if (player != null)
        {
            target = player.transform;
        }
    }

    void Update()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(
            transform.position,
            desiredPosition,
            SP * Time.deltaTime
        );

        transform.position = smoothedPosition;

        transform.LookAt(target);
    }
}
