using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float speedMultiplier = 1f;
    public float acceleration = 10f;
    public float deceleration = 15f;
    
    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector2 currentVelocity;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        // Input handling
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement.Normalize();
    }
    
    void FixedUpdate()
    {
        // Calculate target velocity
        Vector2 targetVelocity = movement * moveSpeed * speedMultiplier;
        
        // Smooth movement
        rb.linearVelocity = Vector2.SmoothDamp(
            rb.linearVelocity,
            targetVelocity,
            ref currentVelocity,
            movement.magnitude > 0.1f ? 1f / acceleration : 1f / deceleration
        );
    }
}