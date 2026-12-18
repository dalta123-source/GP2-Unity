using UnityEngine;

public class FrontWheel : MonoBehaviour
{
    public float shakeAmount = 0.04f;
    public float shakeSpeed = 40f;

    private Vector3 initialLocalPos;
    private float timer;

    private void Awake()
    {
        initialLocalPos = transform.localPosition;
    }

    public void Shake()
    {
        timer += Time.deltaTime * shakeSpeed;
        float offsetY = Mathf.Abs(Mathf.Cos(timer)) * shakeAmount;
        transform.localPosition = initialLocalPos + new Vector3(0f, offsetY, 0f);
    }
}
