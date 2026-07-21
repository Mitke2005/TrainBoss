using UnityEngine;

public class Enemy_Combat : MonoBehaviour
{
    public int damage = 10;
    public Transform attackPoint;
    public float weaponRange;
    public LayerMask playerLayer;
    public float knockbackForce;
    public float stuntime;


    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, playerLayer);
        if(hits.Length > 0)
        {
            PlayerHealth playerHealth = hits[0].GetComponent<PlayerHealth>();
            hits[0].GetComponent<PlayerHealth>().TakeDamage(-damage);
            hits[0].GetComponent<PlayerMovement>().Knockback(transform,knockbackForce,stuntime);
        }
    }
    private void OnDrawGizmosSelected()
    {
        // Tránh lỗi khi attackPoint chưa được gán
        if (attackPoint == null) return;

        // Vẽ một vòng tròn màu đỏ để xem trước tầm chém
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, weaponRange);
    }
}
