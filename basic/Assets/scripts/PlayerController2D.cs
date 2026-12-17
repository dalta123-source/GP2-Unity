using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class PlayerController2D : MonoBehaviour
{
    [Header("이동 설정")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("투명화 (InvisibleItem) 설정")]
    [SerializeField] private float invisibleDuration = 10f;
    [SerializeField] private float invisibleAlpha = 0.4f;

    [Header("유령화 (GhostItem) 설정")]
    [SerializeField] private float ghostDuration = 15f;
    [SerializeField] private float ghostBlinkInterval = 0.2f;
    [SerializeField] private string wallLayerName = "Wall";

    private InputAction moveAction;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveInput;

    private Coroutine invisibleCoroutine;
    private Coroutine ghostCoroutine;

    public bool IsInvisible { get; private set; }
    public bool IsGhost { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Coin>(out var coin))
        {
            coin.Collect();
        }
        else if (other.TryGetComponent<InvisibleItem>(out var invisibleItem))
        {
            invisibleItem.Collect();
            ActivateInvisible();
        }
        else if (other.TryGetComponent<GhostItem>(out var ghostItem))
        {
            ghostItem.Collect();
            ActivateGhost();
        }
    }

    public void ActivateInvisible()
    {
        if (invisibleCoroutine != null)
        {
            StopCoroutine(invisibleCoroutine);
        }
        invisibleCoroutine = StartCoroutine(InvisibleRoutine());
    }

    private IEnumerator InvisibleRoutine()
    {
        IsInvisible = true;

        EnemyAI[] enemies = FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
        foreach (EnemyAI enemy in enemies)
        {
            enemy.ClearTarget();
        }

        if (!IsGhost)
        {
            SetAlpha(invisibleAlpha);
        }

        yield return new WaitForSeconds(invisibleDuration);

        IsInvisible = false;
        if (!IsGhost)
        {
            SetAlpha(1f);
        }
        invisibleCoroutine = null;
    }

    public void ActivateGhost()
    {
        if (ghostCoroutine != null)
        {
            StopCoroutine(ghostCoroutine);
        }
        ghostCoroutine = StartCoroutine(GhostRoutine());
    }

    private IEnumerator GhostRoutine()
    {
        IsGhost = true;

        int playerLayer = gameObject.layer;
        int wallLayer = LayerMask.NameToLayer(wallLayerName);
        if (wallLayer != -1)
        {
            Physics2D.IgnoreLayerCollision(playerLayer, wallLayer, true);
        }

        float elapsed = 0f;
        bool isSemiTransparent = true;

        while (elapsed < ghostDuration)
        {
            SetAlpha(isSemiTransparent ? 0.45f : 0.05f);
            isSemiTransparent = !isSemiTransparent;

            yield return new WaitForSeconds(ghostBlinkInterval);
            elapsed += ghostBlinkInterval;
        }

        if (wallLayer != -1)
        {
            Physics2D.IgnoreLayerCollision(playerLayer, wallLayer, false);
        }

        IsGhost = false;
        SetAlpha(IsInvisible ? invisibleAlpha : 1f);
        ghostCoroutine = null;
    }

    private void SetAlpha(float alpha)
    {
        Color color = spriteRenderer.color;
        color.a = alpha;
        spriteRenderer.color = color;
    }
}
