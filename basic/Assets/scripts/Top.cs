using UnityEngine;

public class Top : MonoBehaviour
{
    public float shakeAmount = 0.03f;
    public float shakeSpeed = 30f;

    private Vector3 initialLocalPos;
    private float timer;

    private void Awake()
    {
        initialLocalPos = transform.localPosition;
    }

    public void Shake()
    {
        timer += Time.deltaTime * shakeSpeed;
        float offsetY = Mathf.Sin(timer) * shakeAmount;
        transform.localPosition = initialLocalPos + new Vector3(0f, offsetY, 0f);
    }
}
