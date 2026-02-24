using UnityEngine;

public class RyuMovement : MonoBehaviour
{
    public float climbSpeed = 3f;
    public float wallJumpForce = 7f;
    public float slideSpeed = 1f;

    public Transform wallCheck;
    public Transform ledgeCheck;
    public LayerMask wallLayer;

    private Rigidbody2D rb;
    private bool isTouchingWall;
    private bool isHanging;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        CheckWall();

        if (isTouchingWall)
        {
            rb.gravityScale = 0;

            float climb = Input.GetAxis("Vertical");
            rb.velocity = new Vector2(0, climb * climbSpeed);

            // Wall Slide
            if (rb.velocity.y < 0)
            {
                rb.velocity = new Vector2(0, -slideSpeed);
            }

            // Wall Jump
            if (Input.GetKeyDown(KeyCode.Space))
            {
                rb.gravityScale = 3;
                rb.velocity = new Vector2(-transform.localScale.x * wallJumpForce, wallJumpForce);
            }

            CheckLedge();
        }
        else if (!isHanging)
        {
            rb.gravityScale = 3;
        }
    }

    void CheckWall()
    {
        isTouchingWall = Physics2D.OverlapCircle(wallCheck.position, 0.2f, wallLayer);
    }

    void CheckLedge()
    {
        bool ledge = Physics2D.OverlapCircle(ledgeCheck.position, 0.2f, wallLayer);

        if (!ledge)
        {
            isHanging = true;
            rb.velocity = Vector2.zero;
        }
        else
        {
            isHanging = false;
        }
    }
}
