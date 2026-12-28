using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    [Header("Movement (Code-Driven, No Animator Position)")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private bool flipWithSpriteRenderer = true;

    [Header("Health & Guard")]
    [SerializeField] private float maxHp = 100f;
    [SerializeField] private float currentHp = 100f;
    [SerializeField, Range(0f, 1f)] private float guardDamageMultiplier = 0f;

    [Header("Clip Timings")]
    [SerializeField] private float idle2DelaySeconds = 300f;
    [SerializeField] private float attackDuration = 0.45f;
    [SerializeField] private float hitDuration = 0.35f;
    [SerializeField] private float crossFadeDuration = 0.05f;

    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int WalkHash = Animator.StringToHash("Walk");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int DeathHash = Animator.StringToHash("Death");
    private static readonly int Idle2Hash = Animator.StringToHash("Idle2");

    private Animator animator;
    private Rigidbody2D rb2d;
    private SpriteRenderer spriteRenderer;

    private InputAction moveAction;
    private InputAction attackAction;
    private InputAction guardAction;

    private float moveInput;
    private float idleTimer;
    private float actionLockTimer;
    private bool isDead;
    private int currentStateHash;

    public float CurrentHp => currentHp;
    public bool IsDead => isDead;
    public bool IsGuarding => !isDead && guardAction != null && guardAction.IsPressed();

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb2d = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        animator.applyRootMotion = false;
        currentHp = Mathf.Clamp(currentHp, 0f, maxHp);

        BuildEmbeddedInputActions();
    }

    private void BuildEmbeddedInputActions()
    {
        moveAction = new InputAction(name: "Move", type: InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");

        attackAction = new InputAction(
            name: "Attack",
            type: InputActionType.Button,
            binding: "<Keyboard>/f"
        );

        guardAction = new InputAction(
            name: "Guard",
            type: InputActionType.Button,
            binding: "<Keyboard>/g"
        );

        attackAction.performed += OnAttackPerformed;
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        attackAction?.Enable();
        guardAction?.Enable();

        if (!isDead)
        {
            PlayState(IdleHash, forceRestart: true);
        }
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        attackAction?.Disable();
        guardAction?.Disable();
    }

    private void OnDestroy()
    {
        if (attackAction != null)
        {
            attackAction.performed -= OnAttackPerformed;
        }

        moveAction?.Dispose();
        attackAction?.Dispose();
        guardAction?.Dispose();
    }

    private void Update()
    {
        if (isDead)
        {
            moveInput = 0f;
            return;
        }

        moveInput = moveAction.ReadValue<float>();

        if (actionLockTimer > 0f)
        {
            actionLockTimer -= Time.deltaTime;
            idleTimer = 0f;
            return;
        }

        bool isMoving = Mathf.Abs(moveInput) > 0.01f;
        bool isGuarding = IsGuarding;

        if (isMoving)
        {
            idleTimer = 0f;
            UpdateFacing(moveInput);
            PlayState(WalkHash);
            return;
        }

        if (isGuarding)
        {
            idleTimer = 0f;
            PlayState(IdleHash);
            return;
        }

        idleTimer += Time.deltaTime;
        if (idleTimer >= idle2DelaySeconds)
        {
            PlayState(Idle2Hash);
        }
        else
        {
            PlayState(IdleHash);
        }
    }

    private void FixedUpdate()
    {
        if (isDead || actionLockTimer > 0f || IsGuarding)
        {
            if (rb2d != null)
            {
                rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);
            }
            return;
        }

        if (rb2d != null)
        {
            rb2d.linearVelocity = new Vector2(moveInput * moveSpeed, rb2d.linearVelocity.y);
        }
        else
        {
            transform.position += new Vector3(moveInput * moveSpeed * Time.fixedDeltaTime, 0f, 0f);
        }
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        if (isDead || actionLockTimer > 0f)
        {
            return;
        }

        idleTimer = 0f;
        actionLockTimer = attackDuration;
        PlayState(AttackHash, forceRestart: true);
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
        {
            return;
        }

        idleTimer = 0f;

        if (IsGuarding)
        {
            float guardedDamage = damage * guardDamageMultiplier;
            currentHp = Mathf.Max(0f, currentHp - guardedDamage);

            if (currentHp <= 0f)
            {
                EnterDeath();
            }
            return;
        }

        currentHp = Mathf.Max(0f, currentHp - damage);

        if (currentHp <= 0f)
        {
            EnterDeath();
            return;
        }

        actionLockTimer = hitDuration;
        PlayState(HitHash, forceRestart: true);
    }

    private void EnterDeath()
    {
        isDead = true;
        moveInput = 0f;
        actionLockTimer = 0f;
        idleTimer = 0f;
        PlayState(DeathHash, forceRestart: true);
    }

    private void UpdateFacing(float horizontalInput)
    {
        bool facingLeft = horizontalInput < 0f;

        if (flipWithSpriteRenderer && spriteRenderer != null)
        {
            spriteRenderer.flipX = facingLeft;
            return;
        }

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (facingLeft ? -1f : 1f);
        transform.localScale = scale;
    }

    private void PlayState(int stateHash, bool forceRestart = false)
    {
        if (!forceRestart && currentStateHash == stateHash)
        {
            return;
        }

        currentStateHash = stateHash;
        animator.CrossFade(stateHash, crossFadeDuration, 0, 0f);
    }

    [ContextMenu("Test Damage (10)")]
    private void TestDamage()
    {
        TakeDamage(10f);
    }
}
