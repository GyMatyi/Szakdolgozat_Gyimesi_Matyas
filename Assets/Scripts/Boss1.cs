using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using static Cinemachine.DocumentationSortingAttribute;

public class Boss1 : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 11;
    private int currentHealth;
    private int damageTakenSinceSpawn = 0;

    [Header("Player")]
    public Transform player;
    private bool playerInRange = false;

    [Header("Movement")]
    public float walkSpeed = 1.5f;
    public float chaseSpeed = 2.5f;
    public float retrieveDistance = 3f;
    private bool facingLeft = true;
    private bool chaseDisabled = false;

    [Header("Attack")]
    public float attackRange = 10f;
    public Transform attackPoint;
    public float attackRadius = 1.96f;
    public LayerMask attackLayer;
    public Transform detectPoint;
    public float distance;
    public LayerMask detectLayer;
    private bool isAttacking = false;
    private bool attackLock = false;


    [Header("Defend")]
    [SerializeField] private bool isDefending = false;
    public bool IsDefending => isDefending;

    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private Transform feetPoint;

    [Header("Boss State")]
    public Animator animator;
    public bool isAngerState = false;
    private bool canTeleport = false;
    

    [Header("Teleport")]
    [SerializeField] private Transform minTeleportPoint; 
    [SerializeField] private Transform maxTeleportPoint;
    [SerializeField] private float minDistanceFromPlayer = 2f;
    private bool lastTeleportedLeft = false;

    [Header("Phase 3 Points")]
    public Transform[] phase3Points;  
    private int currentPhase3PointIndex = 0;
    private bool isTeleporting = false;

    [Header("Snake & Meteor Attack")]
    public GameObject snakePrefab;
    public GameObject meteorPrefab;
    public float meteorCooldown = 5f;
    private bool phase3CoroutineRunning = false;


    [Header("Reward")]
    [SerializeField] private GameObject key;

    public enum LevelMode { Level1, Level2, Level3 }

    [Header("Level Mode")]
    public LevelMode levelMode = LevelMode.Level1;
    


    [Header("AI")]
    private AdaptiveBossAI ai; 
    private float lastAttackTime = 0f;
    private float lastDecisionTime = 0f;

    void Start()
    {
        currentHealth = maxHealth;
        
        if (PlayerBehaviorTracker.Instance != null)
        {
            PlayerBehaviorTracker.Instance.LoadMemoryFromPrefs();
            
        }

        ai = GetComponent<AdaptiveBossAI>();
        if (ai == null)
        {
            ai = gameObject.AddComponent<AdaptiveBossAI>();
        }
 
        AutoDetectLevelBySceneName();

        switch (levelMode)
        {
            case LevelMode.Level1:
                
                
                canTeleport = false;
                Debug.Log("Boss Level1 módban: alap támadások és patrol.");
                break;

            case LevelMode.Level2:
                ActivatePhase2();
                Debug.Log("Boss Level2 módban: teleport + snake támadások aktiválva.");
                break;

            case LevelMode.Level3:
                
                canTeleport = true; 
                StartCoroutine(Level3LogicLoop());
                Debug.Log("Boss Level3 módban: adaptív MI döntések aktiválva.");
                break;
        }
        damageTakenSinceSpawn = 0;
        Debug.Log("Boss LevelMode: " + levelMode);
    }



    void Update()
    {
        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (player == null)
        {
            if (animator != null) animator.SetBool("PlayerDead", true);
            return;
        }

        if (!isAngerState && currentHealth <= maxHealth / 2) ActivateAngerPhase();

        playerInRange = Vector2.Distance(transform.position, player.position) <= attackRange;
        float playerDistance = Vector2.Distance(transform.position, player.position);

        if (playerDistance <= retrieveDistance)
        {
            playerInRange = true;
            chaseDisabled = false; 
        }

        else if (playerDistance <= attackRange && !chaseDisabled)
        {
            playerInRange = true;
        }
        else
        {
            playerInRange = false;

            
            if (playerDistance > attackRange)
                chaseDisabled = false;
        }


        switch (levelMode)
        {
            case LevelMode.Level1:
                HandleLevel1Behavior();
                break;

            case LevelMode.Level2:
                HandleLevel2Behavior();
                break;

            case LevelMode.Level3:
                
                if (!isDefending && !phase3CoroutineRunning)
                {
                    
                    if (player != null)
                    {
                        float dist = Vector2.Distance(transform.position, player.position);
                        if (dist > retrieveDistance)
                            Patrol();
                        else
                            FacePlayer();
                    }
                }
                break;
                

        }
    }

    void HandleLevel1Behavior()
    {
        if (playerInRange)
        {
            FacePlayer();
            if (!isAttacking && Vector2.Distance(transform.position, player.position) <= retrieveDistance)
            {
                StartCoroutine(AttackRoutine());
            }
        }
        else
        {
            Patrol();
        }
    }

    void HandleLevel2Behavior()
    {
        if (playerInRange)
        {
            FacePlayer();
            if (!isAttacking && Vector2.Distance(transform.position, player.position) <= retrieveDistance)
            {
                StartCoroutine(SpawnSnakeRoutine());
            }
            
        }
        else
        {
            Patrol();
        }
    }
    
   
    

    IEnumerator Level3LogicLoop()
    {
        while (true)
        {
            if (player == null) yield break;
            

            if (attackLock || isDefending || phase3CoroutineRunning)
            {
                yield return new WaitForSeconds(0.2f);
                continue;  
            }

            // akkor ha épp nem támad és nem véd
            if (!isAttacking && !isDefending)
            {
                Level3AIDecision();
                
            }

            if (Time.time - lastAttackTime > 7f && playerInRange && !isAttacking && !isDefending && !phase3CoroutineRunning)
            {
                Debug.Log("[AI] Stall detected — forcing meteor attack!");
                phase3CoroutineRunning = true;
                StartCoroutine(Phase3Routine());
            }
   
            yield return new WaitForSeconds(Random.Range(0.2f, 0.5f));
        }
    }
    void Level3AIDecision()
    {
        if (Time.time - lastDecisionTime < Random.Range(0.2f, 0.5f))
            return;

        if (ai == null || player == null) return; 
        if (isAttacking || isDefending) return; // ha épp támad vagy védekezik ne döntsön újra
        if (phase3CoroutineRunning) return; // ha coroutine már fut, ne induljon újra

     

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > attackRange * 2f) return;

   
        playerInRange = distance <= attackRange;

        if (playerInRange) FacePlayer();
        else Patrol();

        var memory = PlayerBehaviorTracker.Instance?.memory;
        if (memory == null) return;

        int samples = memory.GetCombatSamples();
        float defendShare = memory.GetDefendShareCombat();
        float attackShare = memory.GetAttackShareCombat();

        Debug.Log($"[AI-Fuzzy] Level3: attackShare={attackShare:F2}, defendShare={defendShare:F2}, samples={samples}");

        // ha kevés adatunk van random döntés 
        if (samples < 3)
        {
            float rand = Random.value;
            if (rand < 0.33f) StartCoroutine(AttackRoutine());
            else if (rand < 0.66f) StartCoroutine(SpawnSnakeRoutine());
            else StartCoroutine(Phase3Routine());
            return;
        }

        // FUZZY LOGIKA – játékos viselkedés kielemzése
        float aggression = attackShare - defendShare;
        float defensiveness = defendShare - attackShare;
        float selfSuccess = Mathf.Clamp01(ai.GetSuccessRate());

        /*float reaction = Mathf.Clamp01(PlayerBehaviorTracker.Instance.memory.averageReactionTime / 2f);

        float reactionInfluenceDefend = (1f - reaction); // gyors játékos - több defend
        float reactionInfluenceAttack = reaction;  //lassú játékos - több attack*/

        float rawReaction = PlayerBehaviorTracker.Instance.memory.averageReactionTime;

        // ha még nincs adatunk, használjunk semleges értéket
        if (rawReaction <= 0f)
            rawReaction = 0.8f;   // kb. 0.8s „átlagos” reakció

        float reaction = Mathf.Clamp01(rawReaction / 2f);

        float reactionInfluenceDefend = 1f - reaction;
        float reactionInfluenceAttack = reaction;
        // súlyok fuzzy arányban
        float meteorWeight = Mathf.Clamp01((0.5f + aggression * 1.2f) * selfSuccess * reactionInfluenceAttack);    // agresszív játékos - meteor
        float snakeWeight = Mathf.Clamp01((0.4f + defensiveness * 1.2f) * (1.1f - selfSuccess * 0.5f) * reactionInfluenceAttack);  // defenzív játékos - snake
        float defendWeight = Mathf.Clamp01( 0.4f* (1f - Mathf.Abs(aggression)) * (1.05f - selfSuccess * 0.8f)* reactionInfluenceDefend);  // kiegyensúlyozott - defend
        

        float defendAfterMeteor = ai.GetDefendSuccessRate("Meteor");
        float defendAfterAttack = ai.GetDefendSuccessRate("Attack");
        float defendAfterSnake = ai.GetDefendSuccessRate("Snake");

        string lastType = ai.GetLastAttackType();
        float defendRateForLast = ai.GetDefendSuccessRate(lastType);

        // csak azt erősítse amelyik támadástípus után tényleg defendelt
        defendWeight += defendRateForLast * 0.15f;

        defendWeight = Mathf.Clamp(defendWeight, 0f, 0.5f);


        meteorWeight *= 1f - (defendAfterMeteor * 0.7f);
        snakeWeight *= 1f - (defendAfterSnake * 0.7f);

        float meteorSuccess = ai.GetAttackSuccessRate("Meteor");
        float snakeSuccess = ai.GetAttackSuccessRate("Snake");

        meteorWeight *= meteorSuccess;
        snakeWeight *= snakeSuccess;
        // ha a boss túl sokszor sikeresen védekezett csökkentjük a defendWeight-et hogy ne váljon túlságosan passzívvá

        float defendSuccessOverall =
            (ai.GetDefendSuccessRate("Meteor") +
             ai.GetDefendSuccessRate("Attack") +
             ai.GetDefendSuccessRate("Snake")) / 3f;

        // ha az összesített védekezés nagyon rossz (< 20% siker),
        // akkor ne mehessen 50% fölé az esélye
        if (defendSuccessOverall < 0.2f && defendWeight > 0.4f)
        {
            defendWeight = 0.4f;
        }

        // ha magas a sikerarány kisebb eséllyel védekezzen újra
        float defendBias = Mathf.Clamp01(1f - defendSuccessOverall * 0.7f);

        // csökkentjük a védekezési hajlamot
        defendWeight *= Mathf.Lerp(0.8f, 1f, defendBias);

        //támadó opciókat enyhén felerősítjük, hogy agresszívebb legyen
        meteorWeight += (1f - defendBias) * 0.15f;
        snakeWeight += (1f - defendBias) * 0.15f;

        // ha a boss korábban sikeres volt a támadásokban agresszívabbá válik, ha viszont sokat hibázott visszafogja magát

        float aggressionMemory = ai.GetSuccessRate(); // 0–1 közti érték a korábbi sikerarányról
        float aggressionBoost = Mathf.Lerp(0.2f, 0.8f, aggressionMemory);

        // növeljük a támadó opciókat a korábbi sikeresség alapján
        meteorWeight *= 1f + aggressionBoost * 0.4f;
        snakeWeight *= 1f + aggressionBoost * 0.4f;

        // ha nagyon agresszív volt, enyhén csökkentjük a defend súlyát
        defendWeight *= 1f - aggressionBoost * 0.2f; 

        float sum = meteorWeight + snakeWeight + defendWeight;
        meteorWeight /= sum;
        snakeWeight /= sum;
        defendWeight /= sum;

        float r = Random.value;
        if (r < meteorWeight)
        {
            Debug.Log($"[AI] - Meteor ({meteorWeight:P0})");
            phase3CoroutineRunning = true;
            StartCoroutine(Phase3Routine());
        }
        else if (r < meteorWeight + snakeWeight)
        {
            Debug.Log($"[AI] - Snake ({snakeWeight:P0})");
            StartCoroutine(SpawnSnakeRoutine());
            
        }
        else
        {
            Debug.Log($"[AI] - Defend ({defendWeight:P0})");
            StartCoroutine(BossDefendRoutine());
        }

        // memória felejtés minden döntés után
        if (PlayerBehaviorTracker.Instance != null)
            PlayerBehaviorTracker.Instance.memory.DecayMemory(0.9f);

        lastDecisionTime = Time.time;
        Debug.Log($"[AI-Fuzzy] React={reaction:F2}s | Meteor={meteorWeight:F2} | Snake={snakeWeight:F2} | Defend={defendWeight:F2}");


    }


    private void AutoDetectLevelBySceneName()
    {
        string n = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (n.Contains("Level1")) levelMode = LevelMode.Level1;
        else if (n.Contains("Level2")) levelMode = LevelMode.Level2;
        else if (n.Contains("Level3")) levelMode = LevelMode.Level3;
    }

    private IEnumerator Phase3Routine()
    {
        if (levelMode != LevelMode.Level3)
            yield break;

        if (isDefending) yield break;
        attackLock = true;
        isAttacking = true;
        phase3CoroutineRunning = true;

        yield return TeleportPhase3(false);

        FindObjectOfType<AudioManager>().PlaySound("Boss phase3");
        FacePlayer();
        if (animator != null) animator.SetBool("CastMeteor", true);
        yield return new WaitForSeconds(1f);
        ShootMeteorAtPlayer();
        FindObjectOfType<AudioManager>()?.PlaySound("Boss meteor");
        if (animator != null) animator.SetBool("CastMeteor", false);

        if (Random.value < 0.55f)
        {

            FindObjectOfType<AudioManager>().PlaySound("Boss phase3");
            
            yield return new WaitForSeconds(1f);
            yield return TeleportPhase3(false);

            FacePlayer();
            if (animator != null) animator.SetBool("CastMeteor", true);
            yield return new WaitForSeconds(1f);
            ShootMeteorAtPlayer();
            FindObjectOfType<AudioManager>()?.PlaySound("Boss meteor");
            if (animator != null) animator.SetBool("CastMeteor", false);
        }


        // visszatérés idle pontra
        yield return new WaitForSeconds(1f);
        yield return TeleportPhase3(true);

        FacePlayer();

        if (player != null)
        {
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist > retrieveDistance)
                transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
        }
        

        phase3CoroutineRunning = false;
        isAttacking = false;
        attackLock = false;
        lastDecisionTime = Time.time;
        
    }

    void ActivatePhase2()
    {
        
        canTeleport = true;
        chaseSpeed *= 1.5f;
        Debug.Log("Boss entered Phase 2!");

    }

   
    IEnumerator AttackRoutine()
    {
        if (isDefending) yield break;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.white;

        attackLock = true;
        isAttacking = true;
        FacePlayer();
        animator.SetTrigger("Attack");
        yield return new WaitForSeconds(0.8f);
        isAttacking = false;
        attackLock = false;
        lastDecisionTime = Time.time;

    }

    IEnumerator SpawnSnakeRoutine()
    {
        
        if (isDefending) yield break;

        attackLock = true;
        isAttacking = true;
        canTeleport = true;
        PlayRandomBossSound();


        int chainCount = 1; 

        if (levelMode == LevelMode.Level3)
        {
            
            chainCount = 1;

            // max 3 snake egymás után
            int maxChain = 3;

           
            while (chainCount <= maxChain)
            {
                chaseSpeed += 0.1f;
                walkSpeed += 0.1f;
                animator.SetBool("Phase2", true);
                yield return new WaitForSeconds(0.5f);
                SpawnSnake();
                
                yield return TeleportAfterAttack();
                yield return new WaitForSeconds(0.1f);
                FacePlayer();

                animator.SetBool("Phase2", false);
                yield return new WaitForSeconds(0.3f);

                if (Random.value < 0.5f && chainCount < maxChain)
                {
                    chainCount++;   
                }
                else
                {
                    break; 
                }
            }
        }
        else
        {
            chaseSpeed += 0.3f;
            walkSpeed += 0.3f;
            animator.SetBool("Phase2", true);
            yield return new WaitForSeconds(0.5f);
            SpawnSnake();
            

            yield return TeleportAfterAttack();
            FacePlayer();

            animator.SetBool("Phase2", false);
            yield return new WaitForSeconds(0.5f);
        }

        

        isAttacking = false;
        attackLock = false;
        lastDecisionTime = Time.time;
   
    }

    IEnumerator BossDefendRoutine(float defendTime = 3f)
    {
        if (isDefending) yield break; // ne duplikálódjon
        if (isAttacking) yield break; 
      
        attackLock = true;

        if (animator != null)
        {
            FacePlayer();
            animator.SetTrigger("Defend");
            
        }
        
        isDefending = true;
        isAttacking = false;

        PlayerBehaviorTracker.Instance.memory.attackedDuringBossDefend = false;

        FindObjectOfType<AudioManager>()?.PlaySound("Boss defend");
        Debug.Log("Boss védekezik, jelenleg sebezhetetlen.");
        

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color baseColor = Color.white;
        if (sr != null)
            baseColor = sr.color;

        if (sr != null)
            sr.color = Color.cyan;


        float defendStart = Time.time;
        float defendEnd = defendStart + defendTime;

        yield return new WaitForSeconds(defendTime);

        if (sr != null)
            sr.color = baseColor;


        

        if (ai != null && PlayerBehaviorTracker.Instance != null)
        {
            string lastType = ai.GetLastAttackType();

            // A player ütött-e védekezés alatt
            bool wasUseful = PlayerBehaviorTracker.Instance.memory.attackedDuringBossDefend; 

            if (wasUseful)
                Debug.Log($"[DEFEND] Hasznos volt a(z) {lastType} támadás után!");
            else
                Debug.Log($"[DEFEND] Felesleges volt a(z) {lastType} után.");

            // mentjük a tanulást
            ai.UpdateDefendOutcome(lastType, wasUseful);
     
        }



        isDefending = false;
        if (sr != null)
            sr.color = baseColor;

        if (player != null)
        {
            float dist = Vector2.Distance(transform.position, player.position);
            


            // visszatámadás
            if (dist < retrieveDistance * 1.5f)
            {
                isDefending = false;
                Debug.Log("[DEFEND] Ellentámadás közelről!");
                StartCoroutine(AttackRoutine());
            }
            else
            {
                isDefending = false;
                Debug.Log("[DEFEND] Messziről visszatámadás (meteor)!");
                phase3CoroutineRunning = true;
                StartCoroutine(Phase3Routine());
            }
        }

        isDefending = false;
        yield return new WaitForSeconds(0.2f);
        isAttacking = false;
        attackLock = false;

        Debug.Log("Boss védekezése véget ért.");
    }


    public void BossAttack()
    {
        Collider2D collInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, attackLayer);


        if (collInfo != null)
        {
            Player player = collInfo.GetComponent<Player>();
            if (player != null)
            {
                bool wasBlocked = player.IsBlocking;
                player.PlayerTakeDamage(1, this.transform);

                if (ai != null)
                {
                    float successValue = wasBlocked ? 0.4f : 1f;
                    ai.UpdateAttackOutcome("Attack", successValue);
                }
            }
        }
        lastAttackTime = Time.time;
    }

    
    private IEnumerator TeleportAfterAttack()
    {
        if (isTeleporting) yield break;  
        isTeleporting = true;


        if (isDefending) { isTeleporting = false; yield break; }
        if (!canTeleport) { isTeleporting = false; yield break; }
        if (animator != null) animator.SetTrigger("Teleport");
        yield return new WaitForSeconds(0.5f);

        if (this == null || player == null) yield break;

        Vector3 newPos = transform.position;
        int attempts = 0;
        bool teleportLeft = !lastTeleportedLeft;
        lastTeleportedLeft = teleportLeft;

        do
        {
            float randomX = Random.Range(minTeleportPoint.position.x, maxTeleportPoint.position.x);

            if (teleportLeft && randomX > player.position.x)
                randomX = Mathf.Clamp(randomX, minTeleportPoint.position.x, player.position.x - 0.1f);

            if (!teleportLeft && randomX < player.position.x)
                randomX = Mathf.Clamp(randomX, player.position.x + 0.1f, maxTeleportPoint.position.x);

            newPos = new Vector3(randomX, transform.position.y, transform.position.z);
            attempts++;
        } 
        while (Vector2.Distance(newPos, player.position) < minDistanceFromPlayer && attempts < 10);

        transform.position = newPos;
        chaseDisabled = false;

        isTeleporting = false;

    }

    private IEnumerator TeleportPhase3(bool returnToIdle = false)
    {
        if (isDefending) yield break;
        yield return new WaitForSeconds(0.2f);
        if (phase3Points == null || phase3Points.Length == 0) yield break;

        if (animator != null) animator.SetTrigger("Teleport");
        yield return new WaitForSeconds(0.3f);

        int newIndex;

        // ha visszatérés az idle pontra
        if (returnToIdle)
        {
            newIndex = 0;
            
        }
        else
        {

            do
            {
                if (phase3Points.Length > 2)
                    newIndex = Random.Range(1, 3);
                else
                    newIndex = 1;
            }
            while (newIndex == currentPhase3PointIndex && phase3Points.Length > 1);
        }


        currentPhase3PointIndex = newIndex;
        transform.position = phase3Points[currentPhase3PointIndex].position;
        yield return new WaitForSeconds(0.2f);
    } 



    public void Boss1TakeDamage(int damage) {

        if (currentHealth <= 0) {
            return;
        }

        if (isDefending)
        {
            Debug.Log("Boss blokkolta a támadást!");
            
            return;
        }

        
        if (PlayerBehaviorTracker.Instance != null)
        {
            var tracker = PlayerBehaviorTracker.Instance;
            float elapsed = Time.time - lastAttackTime;
            bool reactedInTime = elapsed > 0f && elapsed <= 1.5f;

            // Player harci távolságon belül volt?
            float dist = Vector2.Distance(transform.position, player.position);
            bool playerWasClose = dist <= retrieveDistance;

            // csak akkor számít reakciónak ha a boss utolsó támadására válaszolt a player,és max 1 másodpercen belül
            if (reactedInTime && playerWasClose)
            {
                tracker.memory.RecordReactionTime(elapsed);
            }
        }
        

        CameraShake.instance.Shake(3f, .14f);
        currentHealth -= damage;
        Debug.Log("Boss aktuális HP: " + currentHealth);

        if (levelMode == LevelMode.Level1 || levelMode == LevelMode.Level2)
        {
            damageTakenSinceSpawn += damage;
            if (damageTakenSinceSpawn >= 5)
            {
                Debug.Log("Level1/2: 5 sebzés után távozás");
                damageTakenSinceSpawn = 0;
                
                StartCoroutine(TeleportAndSavePhase("LeaveLevel")); // eltűnik a pályáról level1 és level2-n 5 hit után
                return;
            }
        }
        
        
        
    }


    private IEnumerator TeleportAndSavePhase(string nextPhase)
    {
        // mentés
        if (PlayerBehaviorTracker.Instance != null)
            PlayerBehaviorTracker.Instance.SaveMemoryToPrefs();

        

        // ha meghalt ne tűnjön el teljesen csak reseteljen
        if (nextPhase == "LeaveLevel")
        {
            Debug.Log("Boss eltűnik erről a pályáról (5 sebzés után)");

            FindObjectOfType<AudioManager>().PlaySound("Boss laugh");
            animator.SetTrigger("Teleport");
            yield return new WaitForSeconds(0.5f);

            gameObject.SetActive(false);
            ShowKey();
            yield break;
            
        }

        
    }

    

    void ActivateAngerPhase()
    {
        
        isAngerState = true;
        chaseSpeed += 0.3f;
        walkSpeed += 0.3f;
        Debug.Log("Boss entered Anger state!");
        PlayRandomBossSound();


        //if (canTeleport && !isAttacking && !attackLock && !phase3CoroutineRunning)
          //  StartCoroutine(TeleportAfterAttack());
    }

    
    private void OnDrawGizmosSelected()
    {
        if (detectPoint == null)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(detectPoint.position, Vector2.down * distance);


        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }

    }


    void ShootMeteorAtPlayer()
    {
        if (levelMode != LevelMode.Level3) return;
        if (player == null || meteorPrefab == null) return;

        float offsetX = 1.5f; 
        float horizontalOffset = (player.position.x < transform.position.x) ? -offsetX : offsetX;
        Vector3 spawnPos = transform.position + new Vector3(horizontalOffset, 1.5f, 0f);

        GameObject meteor = Instantiate(meteorPrefab, spawnPos, Quaternion.identity);

        // meteort player felé nézzen (sprite flip)
        meteor.transform.localScale = (player.position.x < transform.position.x) ? new Vector3(-1f, 1f, 1f) : new Vector3(1f, 1f, 1f);

        // ne ütközzön a bosszal 
        Collider2D bossCol = GetComponent<Collider2D>();
        Collider2D meteorCol = meteor.GetComponent<Collider2D>();
        if (bossCol != null && meteorCol != null)
        {
            Physics2D.IgnoreCollision(bossCol, meteorCol);
        }

        MeteorProjectile proj = meteor.GetComponent<MeteorProjectile>();
        if (proj != null)
        {
            proj.SetPlayer(player);   
                                      
        }
        lastAttackTime = Time.time;
        
    }


    void SpawnSnake()
    {
        if (player == null || snakePrefab == null) return;

        // spawn pozicio a player fölött random kis éltéressel
        Vector3 spawnPos = new Vector3(
            player.position.x + Random.Range(-2f, 2f),
            player.position.y + 8f,
            0f
        );

        Instantiate(snakePrefab, spawnPos, Quaternion.identity);
        if (ai != null)
            ai.UpdateAttackOutcome("Snake", 1f);
        lastAttackTime = Time.time;
    }

    void FacePlayer()
    {
        

        if (player == null) return;

        // irányba fordulás
        if (transform.position.x < player.position.x && facingLeft)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facingLeft = false;
        }
        else if (transform.position.x > player.position.x && !facingLeft)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facingLeft = true;
        }

        

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        /*if (distanceToPlayer <= retrieveDistance)
            return;*/
        //  Csak akkor chase-elhet, ha nincs letiltva
        if (!chaseDisabled)
        {
            
            RaycastHit2D hit = Physics2D.Raycast(detectPoint.position, Vector2.down, distance, detectLayer);

            if (hit.collider != null)
            {
                // van talaj
                transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
            }
            else
            {
                // nincs talaj
                facingLeft = !facingLeft;
                transform.eulerAngles = facingLeft ? new Vector3(0, 0, 0) : new Vector3(0, -180, 0);
                chaseDisabled = true;
                playerInRange = false;
            }
        }




    }

    void Patrol()
    {
        transform.Translate(Vector2.left * walkSpeed * Time.deltaTime);

        RaycastHit2D hit = Physics2D.Raycast(detectPoint.position, Vector2.down, distance, detectLayer);
        
        if (!hit)
        {
            if (facingLeft)
            {
                transform.eulerAngles = new Vector3(0, -180, 0);
                facingLeft = false;
            }
            else
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
                facingLeft = true;
            }
            

        }
    }

    private void ShowKey()
    {
        if (key == null)
        {
            
            return;
        }

        
        key.SetActive(true);
        FindObjectOfType<AudioManager>()?.PlaySound("Key popup");


        Vector3 originalPos = key.transform.localPosition;
        key.transform.localScale = Vector3.zero; // kezdje kicsibe

        
        LeanTween.scale(key, Vector3.one, 1f).setEaseOutBack();

        
        LeanTween.moveLocalY(key, originalPos.y + 0.5f, 0.3f)
            .setEaseInOutSine()
            .setLoopPingPong(1);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Trap")
        {
            Die();
        }
    }

    public void PlayRandomBossSound()
    {
        
        string[] sounds =
        {
            "Boss phase2",
            "Boss chargeup",
            "Evil laugh"
        };

        
        int index = Random.Range(0, sounds.Length);

        
        FindObjectOfType<AudioManager>().PlaySound(sounds[index]);
    }


    void Die()
    {
        Debug.Log(this.gameObject.name + " Died");
        CameraShake.instance.Shake(5f, .2f);
        GameObject temp = Instantiate(explosionPrefab, feetPoint.position, Quaternion.identity);
        ScoreManager.instance.AddScore(1000);
        Destroy(temp, .9f);
        StopAllCoroutines();
        FindObjectOfType<AudioManager>().PlaySound("Finish");
        Destroy(this.gameObject);

        ShowKey();
    }


} 




