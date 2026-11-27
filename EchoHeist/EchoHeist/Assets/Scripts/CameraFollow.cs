using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float smoothSpeed = 8f;

    [Header("Map Bounds")]
    [SerializeField] private float minX = -13f;
    [SerializeField] private float maxX = 13f;
    [SerializeField] private float minY = -7.5f;
    [SerializeField] private float maxY = 7.5f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float targetX = Mathf.Clamp(
            player.position.x,
            minX + halfWidth,
            maxX - halfWidth
        );

        float targetY = Mathf.Clamp(
            player.position.y,
            minY + halfHeight,
            maxY - halfHeight
        );

        Vector3 targetPosition =
            new Vector3(
                targetX,
                targetY,
                transform.position.z
            );

        transform.position =
            Vector3.Lerp(
                transform.position,
                targetPosition,
                smoothSpeed * Time.deltaTime
            );
    }
}