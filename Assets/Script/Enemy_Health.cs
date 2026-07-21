//using UnityEngine;

//public class Enemy_Health : MonoBehaviour
//{
//    public int currentHealth;
//    public int maxHealth = 100;
//    public YouWinScript youWinScript;  // Kéo GameObject chứa YouWinScript vào đây
//    private bool isDead;
//    private Boss_Movement bossMovement;
//    private Animator animator;

//    private void Start()
//    {
//        currentHealth = maxHealth;
//        animator = GetComponent<Animator>();
//        bossMovement = GetComponent<Boss_Movement>();
//    }

//    public void TakeDamage(int damage)
//    {
//        if (isDead) return;  // Chặn nhận damage sau khi đã chết

//        currentHealth -= damage;
//        currentHealth = Mathf.Max(currentHealth, 0);  // Không cho xuống dưới 0

//        if (currentHealth <= 0)
//        {
//            //Die();
//            // Báo cho bộ não AI biết là thân xác đã ngỏm để nó reset
//            if (bossMovement != null)
//            {
//                bossMovement.BossDied();
//            }
//            return;  // Tránh gọi TriggerHurt sau khi đã chết
//        }

//        if (bossMovement != null)
//            bossMovement.TriggerHurt();
//    }
//    public void ResetHealth()
//    {
//        isDead = false;
//        currentHealth = maxHealth;
//        // Nếu Boss của ông có thanh máu UI trên đầu, hãy copy lệnh cập nhật UI dán thêm vào đây nhé!
//    }


//    public void Die()
//    {
//        isDead = true;
//        youWinScript.gameWin();      // ← Gọi UI TRƯỚC
//        gameObject.SetActive(false); // ← Tắt enemy SAU
//    }
//}






using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth = 1000;
    public YouWinScript youWinScript;  // Kéo GameObject chứa YouWinScript vào đây
    private bool isDead;
    private Boss_Movement bossMovement;
    private Animator animator;

    private void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        bossMovement = GetComponent<Boss_Movement>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;  // Chặn nhận damage sau khi đã chết

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);  // Không cho xuống dưới 0

        if (currentHealth <= 0)
        {
            Die();
            return;  // Tránh gọi TriggerHurt sau khi đã chết
        }

        if (bossMovement != null)
            bossMovement.TriggerHurt();
    }

    public void Die()
    {
        isDead = true;
        youWinScript.gameWin();      // ← Gọi UI TRƯỚC
        gameObject.SetActive(false); // ← Tắt enemy SAU
    }
}