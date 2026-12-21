using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float jumpForce = 11f;

    [Header("Health & Fall Settings")]
    public int maxHp = 100;
    public int currentHp = 100;
    public int fallDamage = 10;
    public float fallDamageYThreshold = -30f;
    public float restartYThreshold = -392.6f;

    [Header("Head UI (Optional)")]
    public TextMeshPro headHpText;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction jumpAction;

    private int groundContactCount = 0;
    private bool isGrounded => groundContactCount > 0;
    private bool isRestarting = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");

        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");

        currentHp = maxHp;
        SetupHeadHpText();
        UpdateHeadHpUI();
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }

    private void Update()
    {
        if (!isRestarting && transform.position.y < restartYThreshold)
        {
            RestartScene();
            return;
        }

        if (jumpAction.WasPressedThisFrame() && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate()
    {
        float moveInput = moveAction.ReadValue<float>();
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            bool landedOnTop = false;
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    landedOnTop = true;
                    break;
                }
            }

            if (landedOnTop)
            {
                groundContactCount++;

                if (transform.position.y <= fallDamageYThreshold)
                {
                    TakeDamage(fallDamage);
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            groundContactCount = Mathf.Max(0, groundContactCount - 1);
        }
    }

    private void TakeDamage(int damage)
    {
        if (isRestarting) return;

        currentHp = Mathf.Max(0, currentHp - damage);
        UpdateHeadHpUI();

        if (currentHp <= 0)
        {
            RestartScene();
        }
    }

    private void SetupHeadHpText()
    {
        if (headHpText != null) return;

        Transform existing = transform.Find("HeadHPText");
        if (existing != null)
        {
            headHpText = existing.GetComponent<TextMeshPro>();
        }

        if (headHpText == null)
        {
            GameObject textObj = new GameObject("HeadHPText");
            textObj.transform.SetParent(transform);
            textObj.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            textObj.transform.localRotation = Quaternion.identity;
            textObj.transform.localScale = Vector3.one;

            headHpText = textObj.AddComponent<TextMeshPro>();
            headHpText.alignment = TextAlignmentOptions.Center;
            headHpText.fontSize = 4f;
            headHpText.color = Color.white;
            headHpText.sortingOrder = 10;
        }
    }

    private void UpdateHeadHpUI()
    {
        if (headHpText != null)
        {
            headHpText.text = $"HP: {currentHp}";
        }
    }

    private void RestartScene()
    {
        isRestarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
