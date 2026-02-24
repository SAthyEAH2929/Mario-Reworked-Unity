using UnityEngine;

public class LanceMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;

    private Rigidbody2D rb;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Move();
        Combat();
    }

    void Move()
    {
        float move = 0;

        if (Input.GetKey(KeyCode.A))
            move = -1;

        if (Input.GetKey(KeyCode.D))
            move = 1;

        rb.velocity = new Vector2(move * speed, rb.velocity.y);

        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    void Combat()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Debug.Log(gameObject.name + " Attack UP");
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            Debug.Log(gameObject.name + " Attack DOWN");
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            Debug.Log(gameObject.name + " Attack LEFT");
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            Debug.Log(gameObject.name + " Attack RIGHT");
        }
    }
}
