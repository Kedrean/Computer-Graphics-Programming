using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    public GameObject healVFX;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector2 movement;
    private bool isHealing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        healVFX.SetActive(false);
    }

    private void Update()
    {
        // Start healing
        if (Input.GetKeyDown(KeyCode.Space) && !isHealing)
        {
            isHealing = true;
            movement = Vector2.zero;

            animator.SetBool("isRunning", false);
            animator.SetTrigger("Heal");

            healVFX.SetActive(true);
        }

        if (isHealing)
        {
            movement = Vector2.zero;
            return;
        }

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement.Normalize();

        animator.SetBool("isRunning", movement != Vector2.zero);

        if (movement.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (movement.x > 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(
            rb.position +
            movement * moveSpeed * Time.fixedDeltaTime
        );
    }

    // Animation Event placed at the END of the Heal animation
    public void EndHeal()
    {
        Debug.Log("EndHeal called");
        isHealing = false;
        healVFX.SetActive(false);
    }
}