using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHealth;
    public int currentHealth;

    public Animator healthTextAnim;
    public TMP_Text healthText;
    public YouLoseScript YouLoseScript;

    private Player_Block playerBlock;
    private bool isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        healthText.text = "HP: " + currentHealth;
        playerBlock = GetComponent<Player_Block>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;  // Chặn nhận damage sau khi đã chết

        if (playerBlock != null && playerBlock.IsBlocking) return;

        currentHealth += damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        healthTextAnim.Play("HealthBarAnimation");
        healthText.text = "HP: " + currentHealth;

        if (currentHealth <= 0)
        {
            // Die();
        }
    }

    private void Die()
    {
        isDead = true;
        YouLoseScript.gameOver();
        gameObject.SetActive(false);
    }

    // Gọi hồi sinh khi ván chơi mới bắt đầu
    public void ResetHealth()
    {
        isDead = false;
        currentHealth = maxHealth;
        //healthText.text = "HP: " + currentHealth;
        if (healthText != null)
        {
            healthText.text = "HP: " + currentHealth;
        }
    }
}





//--------------------------------FSM----------------------------------
//using TMPro;
//using UnityEngine;

//public class PlayerHealth : MonoBehaviour
//{
//    [SerializeField] int maxHealth;
//    int currentHealth;

//    public Animator healthTextAnim;
//    public TMP_Text healthText;
//    public YouLoseScript YouLoseScript;

//    private Player_Block playerBlock;
//    private bool isDead;

//    private void Start()
//    {
//        currentHealth = maxHealth;
//        healthText.text = "HP: " + currentHealth;
//        playerBlock = GetComponent<Player_Block>();
//    }

//    public void TakeDamage(int damage)
//    {
//        if (isDead) return;  // Chặn nhận damage sau khi đã chết

//        if (playerBlock != null && playerBlock.IsBlocking) return;

//        currentHealth += damage;
//        currentHealth = Mathf.Max(currentHealth, 0);

//        healthTextAnim.Play("HealthBarAnimation");
//        healthText.text = "HP: " + currentHealth;

//        if (currentHealth <= 0)
//        {
//            Die();
//        }
//    }

//    private void Die()
//    {
//        isDead = true;
//        YouLoseScript.gameOver();
//        gameObject.SetActive(false);
//    }
//}