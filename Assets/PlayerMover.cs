using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMover : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float baseMovementSpeed = 6f;
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashCooldown = 1f;

    public float BaseSpeed => baseMovementSpeed;

    private Rigidbody2D rb;
    private bool isDashing;
    private PlayerProgress playerProgress;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerProgress = PlayerProgress.Instance;
    }

    private void Update()
    {
        HandleMovement();
        HandleDash();
    }

    private void HandleMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector2 movement = new Vector2(moveX, moveY).normalized;
        float effectiveSpeed = GetEffectiveSpeed();
        rb.linearVelocity = movement * effectiveSpeed;
    }

    private float GetEffectiveSpeed()
    {
        float speed = baseMovementSpeed;

        // Apply speed multiplier from PlayerProgress
        if (playerProgress != null)
        {
            speed *= playerProgress.speedMultiplier;
        }

        // Apply dash speed if dashing
        if (isDashing)
        {
            speed = dashSpeed;
        }

        return speed;
    }

    private void HandleDash()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isDashing)
        {
            StartCoroutine(Dash());
        }
    }

    private System.Collections.IEnumerator Dash()
    {
        isDashing = true;

        yield return new WaitForSeconds(0.2f);

        isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
    }
}