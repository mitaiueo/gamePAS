using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Player Settings")]
    public float runSpeed = 7f;
    public float jumpForce = 12f;

    [Header("Components")]
    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer sprite;

    [Header("State Check")]
    private float horizontalInput = 0f;
    private bool isGrounded;

    void Update()
    {
        // 1. Input Gerakan Kiri/Kanan
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // 2. Animasi Lari (Speed)
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        }

        // 3. Input Loncat
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (animator != null) animator.SetBool("IsJumping", true);
        }

        // 4. Input Nunduk (Crouch) - Persis Logika Brackeys
        if (Input.GetButtonDown("Crouch"))
        {
            OnCrouching(true);
        }
        else if (Input.GetButtonUp("Crouch"))
        {
            OnCrouching(false);
        }

        // 5. Balik Arah Karakter (Flip)
        if (horizontalInput > 0)
            sprite.flipX = false;
        else if (horizontalInput < 0)
            sprite.flipX = true;
    }

    void FixedUpdate()
    {
        // 6. Gerakkan Fisik Karakter
        rb.linearVelocity = new Vector2(horizontalInput * runSpeed, rb.linearVelocity.y);
    }

    // Fungsi Mendarat (Matahin Animasi Lompat)
    public void OnLanding()
    {
        if (animator != null) animator.SetBool("IsJumping", false);
    }

    // Fungsi Nunduk (Sama persis seperti di Menit 20:08 Video Brackeys!)
    public void OnCrouching(bool isCrouching)
    {
        if (animator != null) animator.SetBool("IsCrouching", isCrouching);
    }

    // --- DETEKSI TABRAKAN TANAH AUTOMATIS ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            OnLanding();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}