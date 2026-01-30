using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2 : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Update()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed) moveInput.y += 1;
        if (Keyboard.current.sKey.isPressed) moveInput.y -= 1;
        if (Keyboard.current.aKey.isPressed) moveInput.x -= 1;
        if (Keyboard.current.dKey.isPressed) moveInput.x += 1;

        if (Keyboard.current.upArrowKey.isPressed) moveInput.y += 1;
        if (Keyboard.current.downArrowKey.isPressed) moveInput.y -= 1;
        if (Keyboard.current.leftArrowKey.isPressed) moveInput.x -= 1;
        if (Keyboard.current.rightArrowKey.isPressed) moveInput.x += 1;

        moveInput = moveInput.normalized;
    }

    void FixedUpdate()
    {
        Vector2 targetPos = rb.position + moveInput * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPos);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("碰撞到：" + collision.gameObject.name);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Item"))
        {
            other.GetComponent<ItemHint>()?.ShowHint();
        }

        if (other.CompareTag("Enemy"))
        {
            Debug.Log("进入战斗！");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Item"))
        {
            other.GetComponent<ItemHint>()?.HideHint();
        }
    }
}
