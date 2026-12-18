using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Car : MonoBehaviour
{
    [Header("Movement & Jump")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    private bool isGrounded = false;

    [Header("Stats")]
    public int fuelCount = 0;
    public int drumCount = 0;

    [Header("Car Parts")]
    public Top top;
    public Bottom bottom;
    public Window window;
    public BackWheel backWheel;
    public FrontWheel frontWheel;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction jumpAction;
    private float moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Keyboard>/w");
        jumpAction.AddBinding("<Keyboard>/upArrow");

        if (top == null) top = GetComponentInChildren<Top>();
        if (bottom == null) bottom = GetComponentInChildren<Bottom>();
        if (window == null) window = GetComponentInChildren<Window>();
        if (backWheel == null) backWheel = GetComponentInChildren<BackWheel>();
        if (frontWheel == null) frontWheel = GetComponentInChildren<FrontWheel>();
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        jumpAction.performed += OnJump;
    }

    private void OnDisable()
    {
        jumpAction.performed -= OnJump;
        moveAction.Disable();
        jumpAction.Disable();
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<float>();

        if (Mathf.Abs(moveInput) > 0.01f && moveSpeed > 0f)
        {
            if (top != null) top.Shake();
            if (bottom != null) bottom.Shake();
            if (window != null) window.Shake();
            if (backWheel != null) backWheel.Shake();
            if (frontWheel != null) frontWheel.Shake();
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (isGrounded && moveSpeed > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        else if (collision.gameObject.CompareTag("Object"))
        {
            CollectObject(collision.gameObject);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Object"))
        {
            CollectObject(other.gameObject);
        }
    }

    private void CollectObject(GameObject obj)
    {
        string objName = obj.name.ToLower();

        if (objName.Contains("fuel") || obj.name.Contains("연료"))
        {
            fuelCount++;
            Debug.Log("연료통 획득! 현재 연료통: " + fuelCount);
        }
        else if (objName.Contains("drum") || obj.name.Contains("드럼"))
        {
            drumCount++;
            Debug.Log("드럼통 획득! 현재 드럼통: " + drumCount);
        }

        Destroy(obj);
    }
}
