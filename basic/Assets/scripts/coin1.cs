using UnityEngine;

public class coin : MonoBehaviour
{
    [Header("회전 설정")]
    [Tooltip("초당 회전 각도 (X, Y, Z)")]
    public Vector3 rotationSpeed = new Vector3(0f, 180f, 0f);

    [Header("주위 빛(Point Light) 설정")]
    [Tooltip("빛의 색상")]
    public Color lightColor = new Color(1f, 0.85f, 0.2f);
    [Tooltip("빛이 퍼지는 범위")]
    public float lightRange = 3.5f;
    [Tooltip("기본 빛의 세기")]
    public float baseIntensity = 2.5f;
    [Tooltip("빛이 은은하게 반짝이는 속도 (0이면 고정)")]
    public float pulseSpeed = 3f;
    [Tooltip("빛의 세기 변화 폭")]
    public float pulseAmount = 0.8f;

    [Header("자체 발광(Emission) 설정")]
    public bool enableEmission = true;
    public float emissionIntensity = 1.5f;

    private Light coinLight;
    private Material coinMaterial;

    void Start()
    {
        SetupLight();
        SetupEmission();
    }

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);

        if (coinLight != null && pulseSpeed > 0f)
        {
            float pulse = Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            coinLight.intensity = Mathf.Max(0f, baseIntensity + pulse);
        }
    }

    private void SetupLight()
    {
        coinLight = GetComponentInChildren<Light>();
        if (coinLight == null)
        {
            GameObject lightObj = new GameObject("CoinGlowLight");
            lightObj.transform.SetParent(transform);
            lightObj.transform.localPosition = Vector3.zero;

            coinLight = lightObj.AddComponent<Light>();
            coinLight.type = LightType.Point;
        }

        coinLight.color = lightColor;
        coinLight.range = lightRange;
        coinLight.intensity = baseIntensity;
    }

    private void SetupEmission()
    {
        if (!enableEmission) return;

        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            coinMaterial = rend.material;
            coinMaterial.EnableKeyword("_EMISSION");
            coinMaterial.SetColor("_EmissionColor", lightColor * emissionIntensity);
        }
    }
}
