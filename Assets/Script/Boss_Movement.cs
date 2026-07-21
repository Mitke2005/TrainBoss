
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.AI;

public class Boss_Movement : MonoBehaviour
{
    public float speed;
    public float playerDetectRange = 4;
    public Transform detectionPoint;
    public float attackrange;
    public float AttackCooldown = 3;
    public LayerMask playerLayer;
    public float hurtDuration = 0.7f;

    private int facingDirection = -15;
    private float attackCooldownTimer;
    private float hurtTimer;
    private EnemyState enemyState, newState;
    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        ChangeState(EnemyState.Idle);
    }

    void Update()
    {
        if (enemyState == EnemyState.Hurting)
        {
            hurtTimer -= Time.deltaTime;
            rb.linearVelocity = Vector2.zero;

            if (hurtTimer <= 0)
                ChangeState(EnemyState.Idle);

            return;
        }

        CheckForPlayer(); // Chỉ chạy khi KHÔNG phải Hurting

        if (attackCooldownTimer > 0)
            attackCooldownTimer -= Time.deltaTime;

        if (enemyState == EnemyState.Chasing)
            Chase();
        else if (enemyState == EnemyState.Attacking)
            rb.linearVelocity = Vector2.zero;
    }
    public void TriggerHurt()
    {
        //hurtTimer = hurtDuration;
        //ChangeState(EnemyState.Hurting);
    }

    void Flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }
    void Chase()
    {
        if (Vector2.Distance(transform.position, player.transform.position) <= attackrange
            && attackCooldownTimer <= 0)
        {
            attackCooldownTimer = AttackCooldown; // chỉ reset ở đây
            ChangeState(EnemyState.Attacking);
            return;
        }

        if (player.position.x > transform.position.x && facingDirection == -15
            || player.position.x < transform.position.x && facingDirection == 15)
        {
            Flip();
        }

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }

    private void CheckForPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            detectionPoint.position, playerDetectRange, playerLayer);

        if (hits.Length > 0)
        {
            player = hits[0].transform;
            float distance = Vector2.Distance(transform.position, player.position);

            // THÊM DÒNG NÀY ĐỂ DEBUG
            Debug.Log($"Distance: {distance} | AttackRange: {attackrange} | Timer: {attackCooldownTimer} | State: {enemyState}");

            if (distance <= attackrange && attackCooldownTimer <= 0)
            {
                ChangeState(EnemyState.Attacking);
            }
            else
            {
                ChangeState(EnemyState.Chasing);
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            ChangeState(EnemyState.Idle);
        }
    }


    void ChangeState(EnemyState newState)
    {
        if (enemyState == EnemyState.Hurting && newState != EnemyState.Idle)
            return;
        if (enemyState == newState) return;

        if (enemyState == EnemyState.Idle)
            anim.SetBool("isIdle", false);
        else if (enemyState == EnemyState.Chasing)
            anim.SetBool("isChasing", false);
        else if (enemyState == EnemyState.Attacking)
            anim.SetBool("isAttacking", false);
        else if (enemyState == EnemyState.Hurting)
            anim.SetBool("isHurting", false);

        enemyState = newState;

        if (enemyState == EnemyState.Idle)
            anim.SetBool("isIdle", true);
        else if (enemyState == EnemyState.Chasing)
            anim.SetBool("isChasing", true);
        else if (enemyState == EnemyState.Attacking)
            anim.SetBool("isAttacking", true);
        else if (enemyState == EnemyState.Hurting)
            anim.SetBool("isHurting", true);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(detectionPoint.position, playerDetectRange);
    }

}

public enum EnemyState
{
    Idle,
    Chasing,
    Attacking,
    Hurting
}





