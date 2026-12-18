using UnityEngine;

public class Bottom : MonoBehaviour
{
    public float shakeAngle = 3f;
    public float shakeSpeed = 30f;

    private float initialZ;
    private float timer;

    private void Awake()
    {
        initialZ = transform.localEulerAngles.z;
    }

    public void Shake()
    {
        timer += Time.deltaTime * shakeSpeed;
        float offsetZ = Mathf.Sin(timer) * shakeAngle;
        transform.localRotation = Quaternion.Euler(0f, 0f, initialZ + offsetZ);
    }
}
