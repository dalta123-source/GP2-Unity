using UnityEngine;

public class Window : MonoBehaviour
{
    public float shakeAmount = 0.02f;
    public float shakeSpeed = 35f;

    private Vector3 initialLocalPos;
    private float timer;

    private void Awake()
    {
        initialLocalPos = transform.localPosition;
    }

    public void Shake()
    {
        timer += Time.deltaTime * shakeSpeed;
        float offsetX = Mathf.Cos(timer) * shakeAmount;
        float offsetY = Mathf.Sin(timer) * shakeAmount;
        transform.localPosition = initialLocalPos + new Vector3(offsetX, offsetY, 0f);
    }
}
