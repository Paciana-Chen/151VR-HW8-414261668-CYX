
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 16f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;

    private bool isGrounded = false;
    private bool reachedGoal = false;
    private float moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (animator != null)
            animator.speed = 0f;
    }

    void Update()
    {
        // 左右移動
        moveInput = Input.GetAxisRaw("Horizontal");

        // 角色方向翻轉
        if (sr != null)
        {
            if (moveInput > 0)
                sr.flipX = false;
            else if (moveInput < 0)
                sr.flipX = true;
        }

        // 走路動畫
        if (animator != null)
        {
            animator.speed =
                Mathf.Abs(moveInput) > 0.01f ? 1f : 0f;
        }

        // Space 跳躍
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed,
            rb.linearVelocity.y
        );
    }

    // 地面與雲朵碰撞判定
    void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    // 碰到終點旗切換場景
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Goal") && !reachedGoal)
        {
            reachedGoal = true;
            SceneManager.LoadScene("ClearScene");
        }
    }
}
