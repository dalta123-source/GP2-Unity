using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("추적 설정")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float detectRange = 7f;

    private Rigidbody2D rb;
    private PlayerController2D targetPlayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void Start()
    {
        targetPlayer = FindFirstObjectByType<PlayerController2D>();
    }

    private void FixedUpdate()
    {
        if (targetPlayer == null || targetPlayer.IsInvisible)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float distance = Vector2.Distance(transform.position, targetPlayer.transform.position);
        if (distance <= detectRange)
        {
            Vector2 direction = ((Vector2)targetPlayer.transform.position - rb.position).normalized;
            rb.linearVelocity = direction * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void ClearTarget()
    {
        rb.linearVelocity = Vector2.zero;
    }
}
