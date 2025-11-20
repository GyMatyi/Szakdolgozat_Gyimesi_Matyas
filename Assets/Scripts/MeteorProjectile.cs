using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteorProjectile : MonoBehaviour
{
    [Header("Meteor Settings")]
    public float speed = 8f;
    public int damage = 1;
    public float curveAmount = 2f;   
    public bool followPlayer = true; 
    [Range(0f, 1f)] public float trackingSmooth = 0.15f; 
    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;

    private bool isExploding = false;
    private Vector2 moveDirection = Vector2.zero;

    public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;

        
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        if (player != null)
        {
            Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
            dir.y += curveAmount * 0.1f;
            moveDirection = dir.normalized;
            transform.localScale = (player.position.x < transform.position.x) ? new Vector3(-1f, 1f, 1f) : new Vector3(1f, 1f, 1f);
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        
        if (rb != null)
        {
            
            rb.gravityScale = 0f;
        }
    }

    private void FixedUpdate()
    {
        if (isExploding) return;

        if (moveDirection.sqrMagnitude == 0f)
        {
            
            if (player != null)
            {
                Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
                dir.y += curveAmount * 0.1f;
                moveDirection = dir.normalized;
            }
            else return;
        }

        if (followPlayer && player != null)
        {
            Vector2 desired = ((Vector2)player.position - (Vector2)transform.position).normalized;
            desired.y += curveAmount * 0.1f;
            desired.Normalize();

            
            moveDirection = Vector2.Lerp(moveDirection, desired, trackingSmooth);

            
            transform.localScale = (player.position.x < transform.position.x) ? new Vector3(-1f, 1f, 1f) : new Vector3(1f, 1f, 1f);
        }

        rb.velocity = moveDirection * speed;
    }

    private bool hasCollided = false;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isExploding || hasCollided) return;
        hasCollided = true;

        
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;
        }

        Player playerScript = collision.gameObject.GetComponent<Player>();
        AdaptiveBossAI ai = FindObjectOfType<AdaptiveBossAI>();

        if (playerScript != null)
        {
            bool wasBlocked = playerScript.IsBlocking;
            playerScript.PlayerTakeDamage(damage, this.transform, false);
            TriggerExplosion();

            if (ai != null)
            {
                float successValue = wasBlocked ? 0.4f : 1f;
                ai.UpdateAttackOutcome("Meteor", successValue);
            }
            return;
        }


        if (collision.gameObject.CompareTag("Ground"))
        {
            if (ai != null)
                ai.UpdateAttackOutcome("Meteor", 0.4f); 
            TriggerExplosion();
        }
    }

    private void TriggerExplosion()
    {
        isExploding = true;
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;
        }

        if (animator != null)
            animator.SetTrigger("Explode");
        else
            Destroy(gameObject);
    }

    
    public void DestroyMeteor()
    {
        Destroy(gameObject);
    }
    

}
