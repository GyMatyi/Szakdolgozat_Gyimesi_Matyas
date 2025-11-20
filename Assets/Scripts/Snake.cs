using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Snake : MonoBehaviour
{
    public float fallSpeed = 5f;    
    public int damage = 1;      

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0; 
        }
    }

    void Update()
    {
        
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        Player playerScript = collision.gameObject.GetComponent<Player>();
        AdaptiveBossAI ai = FindObjectOfType<AdaptiveBossAI>();

        if (playerScript != null)
        {
            playerScript.PlayerTakeDamage(1, transform, false);

            if (ai != null)
                ai.UpdateAttackOutcome("Snake", 1f);

            Destroy(gameObject);
            return;
        }


        
        if (collision.gameObject.CompareTag("Ground"))
        {
            if (ai != null)
                ai.UpdateAttackOutcome("Snake", 0.4f);
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Boss"))
        {
            if (ai != null)
                ai.UpdateAttackOutcome("Snake", 0.4f);
            Destroy(gameObject);
        }
    }
}
