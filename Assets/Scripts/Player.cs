using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class Player : MonoBehaviour
{
    [Header("UI")] 
    [SerializeField] private GameObject victoryUiPanel; //publicokat SerializeField private-ra tettuk, hogy tisztabb legyen
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private int currentCoin = 0;
    [SerializeField] private Text currentCoinText;
    [SerializeField] private Image[] hearts;
    public GameObject pauseButton;
    [SerializeField] private GameObject expolisonPrefab;
    [SerializeField] private GameObject floatingTextPrefab;

    [Space(10)] //unitybe hely a sorok között a scriptbe
    [SerializeField] private int maxHealth = 3;

    [Header("Player Movement")]
    private float movement;
    [SerializeField] public float speed = 7f;
    [SerializeField] private float jumpHeight = 10f;
    public static bool inputEnabled = true; // ez vezérli hogy lehet-e irányítani a playert
    private bool facingRight = true;
    private bool isGround = true;

    [Header("Dust Effect")]
    [SerializeField] private GameObject dustEffectPrefab;
    [SerializeField] private Transform dustPoint;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private float groundCheckRadius = 0.5f;
    [SerializeField] private LayerMask groundCheckLayer;

    
    private bool isWon = false;
    private bool isBlocking = false;
    public bool IsBlocking => isBlocking;


    private Rigidbody2D rb;
    private Animator animator;
    

    [Header("Player Attack")]
    [SerializeField] private Transform attackPoint;
    public float attackRadius = 1.5f;
    public LayerMask targetLayer;
    [SerializeField] private float attackCooldown = 0.5f;
    private float nextAttackTime = 0.2f;
    private bool isAttacking = false;
    

    void Start()
    {
        rb = this.GetComponent<Rigidbody2D>(); //rb, animator, attackPoint-ot private-re tettük hogy tisztább legyen a kód, ezért a start funkciónál hivatkozunk rá
        animator = this.GetComponent<Animator>();
        

    }

    
    void Update()
    {

        Collider2D groundHit = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundCheckLayer);
        isGround = groundHit != null;
        if (!inputEnabled) return;
        

        if (isWon) {
            animator.SetFloat("Walk", 0);
            movement = 0f;
            speed = 0f;
            return;
        } 

        if (maxHealth <= 0) {
            Die();
        }

        for (int i = 0; i < hearts.Length; i++) 
        {
            if (i < maxHealth) {
                hearts[i].enabled = true;
            }
            else {
                hearts[i].enabled = false;

            }
        }

        currentCoinText.text = currentCoin.ToString();
     
        movement = Input.GetAxis("Horizontal");

        if (movement < 0f && facingRight == true) {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facingRight = false;
        }
        else if (movement > 0f && facingRight == false) {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facingRight = true;
        }

        if (Input.GetKey(KeyCode.Space) && isGround == true) {
            Jump();
            animator.SetBool("Jump", true);
            isGround = false;

        }

        if (Mathf.Abs(movement) > .1f) {
            animator.SetFloat("Walk", 1f);
        }
        else if (movement < .1f) {
            animator.SetFloat("Walk", 0f);
        }

        

        if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime && !isAttacking)
        {
            isAttacking = true;
            nextAttackTime = Time.time + attackCooldown;

            if (PlayerBehaviorTracker.Instance != null && PlayerBehaviorTracker.Instance.memory != null)
            {
                PlayerBehaviorTracker.Instance.memory.lastAttackTimestamp = Time.time;
                
            }


            FindObjectOfType<AudioManager>().PlaySound("Attack");
            PlayerBehaviorTracker.Instance?.RecordPlayerAttack();
            
            

            int randomIndex = Random.Range(0, 3);
            if (randomIndex == 0)
            {
                animator.SetTrigger("Attack1");
            }
            else if (randomIndex == 1)
            {
                animator.SetTrigger("Attack2");
            }
            else
            {
                animator.SetTrigger("Attack3");
            }

            Invoke(nameof(ResetAttack), 0.8f);
        }

        Collider2D collisionInfo =  Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundCheckLayer);
        if (collisionInfo) { 
            isGround = true;
        }
        else {
            isGround = false;

        }

        if (Input.GetMouseButtonDown(1)) 
        {
            isBlocking = true;
            speed *= 0.3f;
            FindObjectOfType<AudioManager>().PlaySound("Shield");
            animator.SetBool("isBlocking", true);
            PlayerBehaviorTracker.Instance?.RecordPlayerDefend();

        }
        if (Input.GetMouseButtonUp(1)) 
        {
            speed = 7f;
            isBlocking = false;
            animator.SetBool("isBlocking", false);
            

        }
    }

    private void FixedUpdate()
    {
        transform.position += new Vector3(movement, 0f, 0f) * Time.fixedDeltaTime * speed;   
    }

    void Jump() {
        if (!inputEnabled) return;
        Vector2 velocity = rb.velocity;
        velocity.y = jumpHeight;
        rb.velocity = velocity;

        var audio = FindObjectOfType<AudioManager>();
        if (audio != null)
        {
            audio.PlaySound("Jump");
        }
        //FindObjectOfType<AudioManager>().PlaySound("Jump");

    }

    public void PlayerAttack() {
        if (!inputEnabled) return;
        Collider2D hitInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, targetLayer );
        if (hitInfo == null) return;

        Enemy enemy = hitInfo.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.EnemyTakeDamage(1);

            GameObject tempFloatingText = Instantiate(floatingTextPrefab, hitInfo.transform.position, Quaternion.identity);
            tempFloatingText.GetComponent<FloatingText>()?.Setup(false); // nem védekezik
            Destroy(tempFloatingText, 1.12f);
            return;
        }

        // boss 
        Boss1 boss = hitInfo.GetComponent<Boss1>();
        if (boss != null)
        {
            bool blocked = boss.IsDefending;

            

            if (!blocked)
            {
                boss.Boss1TakeDamage(1);
            }
            else 
            {
                PlayerBehaviorTracker.Instance.memory.attackedDuringBossDefend = true;
            }

            PlayerBehaviorTracker.Instance.memory.attackedDuringBossDefend = true;





            GameObject tempFloatingText = Instantiate(floatingTextPrefab, hitInfo.transform.position, Quaternion.identity);
            tempFloatingText.GetComponent<FloatingText>()?.Setup(blocked); // itt kapja meg hogy védekezik-e
            Destroy(tempFloatingText, 1.12f);
        }
        
    }

    void ShowDustEffect() {
        GameObject tempDustEffect = Instantiate(dustEffectPrefab, dustPoint.position, Quaternion.identity);
        Destroy(tempDustEffect, 0.31f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground") {
            isGround = true;
            ShowDustEffect();
            animator.SetBool("Jump", false);
        }

        if (collision.gameObject.tag == "MovingPlatform")
        {
            
            this.transform.parent = collision.gameObject.transform;
            isGround = true;
            ShowDustEffect();
            animator.SetBool("Jump", false);

        }

    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (collision.gameObject.CompareTag("MovingPlatform"))
        {
            StartCoroutine(UnparentNextFrame());
        }
    }

    private IEnumerator UnparentNextFrame()
    {
        yield return null; 
        transform.SetParent(null);
    }



    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.tag == "Coin")
        {
            currentCoin++; //+1 coint adunk hozzá
            ScoreManager.instance.AddScore(100);
            FindObjectOfType<AudioManager>().PlaySound("Coin");
            other.gameObject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Collect");
            Destroy(other.gameObject, 1f);
        }

        if (other.gameObject.tag == "Heart") {
            if (maxHealth >= 3) {
                return;
            }
            else {
               
                maxHealth += 1;

                
                var heartAnim = other.gameObject.transform.GetChild(0).GetComponent<Animator>();
                if (heartAnim != null && heartAnim.runtimeAnimatorController != null)
                {
                    heartAnim.SetTrigger("HeartCollected");
                }

                var audio = FindObjectOfType<AudioManager>();
                audio?.PlaySound("Heal Pickup");

                Destroy(other.gameObject, 1f);
            }

        } //asd

        
        if (other.gameObject.tag == "Trap") {
            Die();
        }

        if (other.gameObject.tag == "Key") {
            pauseButton.SetActive(false);
            victoryUiPanel.transform.LeanMoveLocalY(0f, 1f).setEaseInOutBounce();
            ScoreManager.instance.AddScore(300);
            isWon = true;
            FindObjectOfType<AudioManager>().PlaySound("Key");
            other.gameObject.transform.GetComponent<Animator>().SetTrigger("Collect");
            Destroy(other.gameObject, 1f);
            
        }

        if (other.gameObject.tag == "Key3")
        {
            pauseButton.SetActive(false);
            SceneManager.LoadScene("Victory");
            ScoreManager.instance.AddScore(500);
            isWon = true;
            FindObjectOfType<AudioManager>().PlaySound("Key");
            other.gameObject.transform.GetComponent<Animator>().SetTrigger("Collect");
            Destroy(other.gameObject, 1f);

        }
    }

    public void PlayerTakeDamage(int damage, Transform attacker, bool ignoreShield = false) {

        
        if (maxHealth <= 0) {
            return;
        }
        if (!ignoreShield && isBlocking)
        {
            float directionToAttacker = attacker.position.x - transform.position.x;

            if (facingRight && directionToAttacker > 0)
            {
                Debug.Log("Attack blocked (facing right)");
                FindObjectOfType<AudioManager>().PlaySound("Shield Block");
                return;
            }
            else if (!facingRight && directionToAttacker < 0)
            {
                Debug.Log("Attack blocked (facing left)");
                FindObjectOfType<AudioManager>().PlaySound("Shield Block");
                return;
            }

        }
        maxHealth -= damage;
        Debug.Log("Player took " + damage + " damage!");
        FindObjectOfType<AudioManager>().PlaySound("Player Hit");
        CameraShake.instance.Shake(3f, .14f);
        
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheckPoint == null) {
            return;
        }
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);

        if (attackPoint == null) {
            return;
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);

    }

    void ResetAttack()
    {
        isAttacking = false;
    }

    void Die() {
        Debug.Log(this.transform.name + " died");
        pauseButton.SetActive(false);
        gameOverPanel.transform.LeanMoveLocalY(0f, 1f).setEaseOutExpo();
        FindObjectOfType<AudioManager>().PlaySound("Player Death");
        CameraShake.instance.Shake(5f, .2f);
        GameObject temp = Instantiate(expolisonPrefab, transform.position, Quaternion.identity);
        Destroy(temp, .9f);
        Destroy(this.gameObject);
        FindObjectOfType<AudioManager>().PlaySound("Game Over");
    }
}
