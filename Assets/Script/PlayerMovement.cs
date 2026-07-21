//using System.Collections;
//using UnityEngine;

//public class PlayerMovement : MonoBehaviour
//{
//    public float speed = 3f;
//    public Rigidbody2D rb;
//    public Animator anim;
//    public Player_Combat player_Combat;

//    private bool isKnockback;
//    public float force;

//    void Update()
//    {
//        if (Input.GetButtonDown("Attack"))
//        {
//            player_Combat.Attack();
//        }
//    }
//    // 1. Phải thêm kiểu dữ liệu 'int' ở đây
//    public int facingDirection = 1;

//    void FixedUpdate()
//    {
//        if (isKnockback == false)
//        {
//            // Lấy input (Nếu bạn vẫn dùng Input Manager cũ như đã chỉnh ở bước trước)
//            float horizontal = Input.GetAxisRaw("Horizontal");
//            float vertical = Input.GetAxisRaw("Vertical");

//            // 2. Logic Flip: Chỉ flip khi có nhấn phím (horizontal != 0)
//            if (horizontal > 0 && facingDirection == -1)
//            {
//                Flip();
//            }
//            else if (horizontal < 0 && facingDirection == 1)
//            {
//                Flip();
//            }

//            // Cập nhật Animator
//            anim.SetFloat("horizontal", Mathf.Abs(horizontal));
//            anim.SetFloat("vertical", Mathf.Abs(vertical));

//            // Di chuyển nhân vật
//            rb.linearVelocity = new Vector2(horizontal, vertical).normalized * speed;
//        }
//    }

//    void Flip()
//    {
//        // Đảo ngược hướng hiện tại
//        facingDirection *= -1;

//        // Cập nhật lại localScale
//        Vector3 currentScale = transform.localScale;
//        currentScale.x *= -1;
//        transform.localScale = currentScale;
//    }

//    public void Knockback(Transform enemy, float force, float stuntime)
//    {
//        isKnockback = true;
//        Vector2 direction = (transform.position - enemy.position).normalized;
//        rb.linearVelocity = direction * force;
//        StartCoroutine(KnockbackCounter(stuntime));
//    }
//    IEnumerator KnockbackCounter(float stuntime)
//    {
//        yield return new WaitForSeconds(stuntime);
//        rb.linearVelocity = Vector2.zero;
//        isKnockback = false;
//    }
//}






using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 3f;
    public Rigidbody2D rb;
    public Animator anim;
    public Player_Combat player_Combat;

    private bool isKnockback;


    void Update()
    {
        if (Input.GetButtonDown("Attack"))
        {
            player_Combat.Attack();
        }
    }
    // 1. Phải thêm kiểu dữ liệu 'int' ở đây
    public int facingDirection = 1;

    void FixedUpdate()
    {
        if (isKnockback == false)
        {
            // Lấy input (Nếu bạn vẫn dùng Input Manager cũ như đã chỉnh ở bước trước)
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            // 2. Logic Flip: Chỉ flip khi có nhấn phím (horizontal != 0)
            if (horizontal > 0 && facingDirection == -1)
            {
                Flip();
            }
            else if (horizontal < 0 && facingDirection == 1)
            {
                Flip();
            }

            // Cập nhật Animator
            anim.SetFloat("horizontal", Mathf.Abs(horizontal));
            anim.SetFloat("vertical", Mathf.Abs(vertical));

            // Di chuyển nhân vật
            rb.linearVelocity = new Vector2(horizontal, vertical).normalized * speed;
        }
    }

    void Flip()
    {
        // Đảo ngược hướng hiện tại
        facingDirection *= -1;

        // Cập nhật lại localScale
        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1;
        transform.localScale = currentScale;
    }

    public void Knockback(Transform enemy, float force, float stuntime)
    {
        isKnockback = true;
        Vector2 direction = (transform.position - enemy.position).normalized;
        rb.linearVelocity = direction * force;
        StartCoroutine(KnockbackCounter(stuntime));
    }
    IEnumerator KnockbackCounter(float stuntime)
    {
        yield return new WaitForSeconds(stuntime);
        rb.linearVelocity = Vector2.zero;
        isKnockback = false;
    }
}