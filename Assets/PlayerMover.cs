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
    private float currentSpeed;
    private bool isDashing;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = baseMovementSpeed;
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
        rb.linearVelocity = movement * currentSpeed;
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
        float originalSpeed = currentSpeed;
        currentSpeed = dashSpeed;
        
        yield return new WaitForSeconds(0.2f);
        
        currentSpeed = originalSpeed;
        yield return new WaitForSeconds(dashCooldown);
        
        isDashing = false;
    }

    public void AddSpeedBonus(float bonus)
    {
        currentSpeed += bonus;
    }
}