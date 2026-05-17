using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 10f;
    public float gravityMultiplier = 1f;
    // 1.15 handle game over state
    public bool gameOver = false;
    private Rigidbody rb;
    private Collider playerCollider;
    private InputActionMap playerActions;
    private InputAction jumpAction;

    // 1.7 Add a boolean to check if the player is on the ground
    private bool isOnGround = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        playerActions = InputSystem.actions.FindActionMap("Player");
        jumpAction = playerActions?.FindAction("Jump");
    }

    void OnEnable()
    {
        playerActions?.Enable();
    }

    void OnDisable()
    {
        playerActions?.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 1.6 Apply gravity multiplier
        Physics.gravity *= gravityMultiplier;
    }

    // Update is called once per frame
    void Update()
    {
        // 1.16 if game over, stop the player from moving or jumping
        if (gameOver)
        {
            return;
        }

        // 1.7 add isOnGround check before allowing the player to jump
        if (jumpAction != null && jumpAction.triggered && isOnGround)
        {
            // 1.5 make it jump
            rb.AddForce(jumpForce * Vector3.up, ForceMode.Impulse);
            // 1.7 set isOnGround to false when the player jumps
            isOnGround = false;
        }
    }

    private void FixedUpdate()
    {
        if (gameOver || playerCollider == null)
        {
            return;
        }

        Collider[] hits = Physics.OverlapBox(
            playerCollider.bounds.center,
            playerCollider.bounds.extents,
            transform.rotation
        );

        foreach (Collider hit in hits)
        {
            if (hit != playerCollider && IsObstacle(hit.gameObject))
            {
                GameOver();
                return;
            }
        }
    }

    // 1.7 Set isOnGround to true when the player collides with the ground
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
        }
        // 1.15 handle game over state when colliding with an obstacle
        else if (IsObstacle(collision.gameObject))
        {
            GameOver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsObstacle(other.gameObject))
        {
            GameOver();
        }
    }

    private bool IsObstacle(GameObject other)
    {
        return other.CompareTag("Obstacle")
            || other.transform.root.CompareTag("Obstacle")
            || other.GetComponentInParent<MoveLeft>() != null;
    }

    private void GameOver()
    {
        Debug.Log("Game Over!");
        gameOver = true;
    }
}
