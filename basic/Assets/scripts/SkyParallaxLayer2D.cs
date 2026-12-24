using UnityEngine;

public class SkyParallaxLayer2D : MonoBehaviour
{
    [Header("Parallax Settings")]
    [SerializeField] private float scrollSpeed = 1f;
    [SerializeField] private float cameraFollowFactor = 0.2f;
    [SerializeField] private float wrapHalfHeight = 9.5f;
    [SerializeField] private bool wrapChildren = true;

    private Transform targetCamera;
    private Vector3 lastCameraPosition;
    private Vector3 basePosition;

    public void Configure(float speed, float followFactor, float halfHeight, bool enableWrap)
    {
        scrollSpeed = speed;
        cameraFollowFactor = followFactor;
        wrapHalfHeight = halfHeight;
        wrapChildren = enableWrap;
    }

    private void Start()
    {
        basePosition = transform.position;
        if (Camera.main != null)
        {
            targetCamera = Camera.main.transform;
            lastCameraPosition = targetCamera.position;
        }
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;

        if (targetCamera == null && Camera.main != null)
        {
            targetCamera = Camera.main.transform;
            lastCameraPosition = targetCamera.position;
        }

        Vector3 camDelta = Vector3.zero;
        if (targetCamera != null)
        {
            camDelta = targetCamera.position - lastCameraPosition;
            lastCameraPosition = targetCamera.position;
        }

        if (!wrapChildren)
        {
            basePosition.x += camDelta.x * (1f - cameraFollowFactor);
            basePosition.y += camDelta.y * (1f - cameraFollowFactor);
            transform.position = basePosition;
            return;
        }

        float moveX = -camDelta.x * cameraFollowFactor;
        float moveY = -scrollSpeed * dt - camDelta.y * cameraFollowFactor;

        int childCount = transform.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);
            Vector3 pos = child.localPosition;
            pos.x += moveX;
            pos.y += moveY;

            if (pos.y < -wrapHalfHeight)
            {
                pos.y += wrapHalfHeight * 2f;
            }
            else if (pos.y > wrapHalfHeight)
            {
                pos.y -= wrapHalfHeight * 2f;
            }

            child.localPosition = pos;
        }
    }
}
