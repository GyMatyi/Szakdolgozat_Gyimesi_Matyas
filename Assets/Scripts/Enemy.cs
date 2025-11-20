using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHealth = 3;
    public Animator animator;
    public Transform player;
    public float attackRange = 10f;
    private bool playerInRange = false;
    public float walkSpeed = 1.5f;
    public float chaseSpeed = 2.5f;
    public float retrieveDistance = 2.5f;

    public Transform detectPoint;
    public float distance;
    public LayerMask detectLayer;
    private bool facingLeft = true;

    public Transform attackPoint;
    public float attackRadius = 2f;
    public LayerMask attackLayer;


    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private Transform feetPoint;

    private bool chaseDisabled = false;

    
    void Update()
    {
        if (maxHealth <= 0) {
            Die();
        }

        if (player == null) {
            if (animator != null)
                animator.SetBool("PlayerDead", true);
            return;

        }

        if (Vector2.Distance(transform.position, player.position) <= attackRange)
        {
            if (!chaseDisabled) 
                playerInRange = true;

        }
        else {
            playerInRange = false;

            if (Vector2.Distance(transform.position, player.position) > retrieveDistance)
                chaseDisabled = false;
        }

        if (playerInRange) {

            if (transform.position.x < player.position.x && facingLeft) {
                transform.eulerAngles = new Vector3(0f, -180f, 0f);
                facingLeft = false;           
            }
            else if (transform.position.x > player.position.x && facingLeft == false) {
                transform.eulerAngles = new Vector3(0f, 0f, 0f);
                facingLeft = true;
            }
                
            
            if (Vector2.Distance(transform.position, player.position) > retrieveDistance) {
                if (animator != null)
                    animator.SetBool("Attack", false);
                
                // szél ellenõrzés chase közben is
                RaycastHit2D hit = Physics2D.Raycast(detectPoint.position, Vector2.down, distance, detectLayer);
                
                if (hit.collider == null)
                {
        
                    facingLeft = !facingLeft;
                    transform.eulerAngles = facingLeft ? new Vector3(0, 0, 0) : new Vector3(0, -180, 0);
                    playerInRange = false;
                    chaseDisabled = true;
                }
                else
                {
                    
                    if (!chaseDisabled)
                        transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);

                }
            }
            else {
                if (animator != null)
                    animator.SetBool("Attack", true);
            }

            

        }
        else {
            

            Vector2 moveDir = facingLeft ? Vector2.left : Vector2.right;
            
            transform.position += (Vector3)(moveDir * walkSpeed * Time.deltaTime);


            RaycastHit2D hit = Physics2D.Raycast(detectPoint.position, Vector2.down, distance, detectLayer);


            
            if (hit == false)
            {
                // irányváltás
                facingLeft = !facingLeft;

                // sprite megfordítása
                if (facingLeft)
                {
                    transform.eulerAngles = new Vector3(0, 0, 0);
                }
                else
                {
                    transform.eulerAngles = new Vector3(0, -180, 0);
                }
            }



        }
        
    }

    
    public void Attack() {
        Collider2D collInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, attackLayer);
        
        
        if (collInfo != null)
        {
            Player player = collInfo.GetComponent<Player>();
            if (player != null)
            {
                player.PlayerTakeDamage(1, this.transform);
                
            }
        }
    }

    public void EnemyTakeDamage(int damage) {
        if (maxHealth <= 0) { 
            return; 
        }
        CameraShake.instance.Shake(3f, .14f);
        maxHealth -= damage;

    }

    private void OnDrawGizmosSelected()
    {
        if (detectPoint == null) {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(detectPoint.position, Vector2.down * distance);
        

        if (attackPoint != null) {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
        
    }

    public void Die() {
        Debug.Log(this.gameObject.name + " died");
        CameraShake.instance.Shake(5f, .2f);
        GameObject temp= Instantiate(explosionPrefab, feetPoint.position, Quaternion.identity);
        ScoreManager.instance.AddScore(200);
        Destroy(temp, .9f);
        Destroy(this.gameObject);
    }
}
