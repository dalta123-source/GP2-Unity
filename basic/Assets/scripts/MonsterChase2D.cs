using UnityEngine;

public class MonsterChase2D : MonoBehaviour
{
    [Header("Target & Chase Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float chaseSpeed = 3f;
    [SerializeField] private float detectRange = 8f;
    [SerializeField] private float stopDistance = 0.5f;

    private Rigidbody2D rb;
    private Vector2 moveDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        FindPlayerIfNeeded();
    }

    private void Update()
    {
        if (target == null)
        {
            FindPlayerIfNeeded();
            moveDirection = Vector2.zero;
            return;
        }

        Vector2 toTarget = (Vector2)target.position - (Vector2)transform.position;
        float distance = toTarget.magnitude;

        if (distance <= detectRange && distance > stopDistance)
        {
            moveDirection = toTarget.normalized;
        }
        else
        {
            moveDirection = Vector2.zero;
        }

        if (rb == null && moveDirection != Vector2.zero)
        {
            transform.position += (Vector3)(moveDirection * (chaseSpeed * Time.deltaTime));
        }
    }

    private void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = moveDirection * chaseSpeed;
        }
    }

    private void FindPlayerIfNeeded()
    {
        if (target != null)
        {
            return;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null)
        {
            target = playerObj.transform;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}
