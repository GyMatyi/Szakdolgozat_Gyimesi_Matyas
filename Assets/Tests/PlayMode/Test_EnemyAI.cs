using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;
using System.Reflection;

public class Test_EnemyAI
{
    private Enemy enemy;
    private GameObject enemyObj;
    private GameObject playerObj;
    private GameObject detectGO;

    [SetUp]
    public void Setup()
    {

        enemyObj = new GameObject("Enemy");
        enemy = enemyObj.AddComponent<Enemy>();



        detectGO = new GameObject("DetectPoint");
        detectGO.transform.parent = enemyObj.transform;
        detectGO.transform.localPosition = Vector3.zero;
        enemy.detectPoint = detectGO.transform;
        enemy.distance = 1.5f;


        playerObj = new GameObject("Player");
        enemy.player = playerObj.transform;


        enemy.detectLayer = ~0;


        enemy.enabled = false;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(enemyObj);
        Object.DestroyImmediate(playerObj);
        Object.DestroyImmediate(detectGO);
    }

    [UnityTest]
    public IEnumerator Enemy_Turns_At_Platform_Edge()
    {

        var flags = BindingFlags.NonPublic | BindingFlags.Instance;


        typeof(Enemy)
            .GetField("facingLeft", flags)
            .SetValue(enemy, true);

        enemy.transform.position = Vector3.zero;


        playerObj.transform.position = new Vector3(100f, 0f, 0f);


        typeof(Enemy)
            .GetField("playerInRange", flags)
            .SetValue(enemy, false);


        enemy.SendMessage("Update");
        yield return null;


        bool newFacingLeft = (bool)typeof(Enemy)
            .GetField("facingLeft", flags)
            .GetValue(enemy);


        Assert.IsFalse(newFacingLeft, "Enemy-nek meg kell fordulnia, ha nincs talaj a lába alatt és nincs a player közel.");
    }

    [UnityTest]
    public IEnumerator Enemy_Chase_If_Player_Close()
    {
        var flags = BindingFlags.NonPublic | BindingFlags.Instance;

        
        enemy.maxHealth = 3;

        typeof(Enemy)
            .GetField("chaseDisabled", flags)
            .SetValue(enemy, false);

        enemy.attackRange = 10f;      
        enemy.retrieveDistance = 2f;  
        enemy.chaseSpeed = 5f;

        
        GameObject ground = new GameObject("Ground");
        ground.transform.position = new Vector3(0, -1, 0);
        ground.transform.localScale = new Vector3(50, 1, 1);
        var col2D = ground.AddComponent<BoxCollider2D>();

        
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer == -1)
        {
            
            groundLayer = 0;
        }
        ground.layer = groundLayer;
        enemy.detectLayer = 1 << groundLayer;   

        enemy.distance = 5f;
        enemy.detectPoint.position = new Vector3(0, 0, 0);

        
        enemy.transform.position = Vector3.zero;         
        playerObj.transform.position = new Vector3(5f, 0f, 0f); 

        

        float before = enemy.transform.position.x;

        
        for (int i = 0; i < 5; i++)
        {
            enemy.SendMessage("Update");
            yield return null;
        }

        float after = enemy.transform.position.x;

        Debug.Log($"[TEST] Enemy before X={before}, after X={after}, dist={Vector2.Distance(enemy.transform.position, playerObj.transform.position)}");

        Assert.Greater(after, before, "Enemy-nek közelebb kell kerülnie a playerhez chase közben (jobbra).");

        Object.Destroy(ground);
    }

    [UnityTest]
    public IEnumerator Enemy_Raycast_DetectsGround_NoTurn()
    {
        var flags = BindingFlags.NonPublic | BindingFlags.Instance;

        
        typeof(Enemy)
            .GetField("facingLeft", flags)
            .SetValue(enemy, true);

        enemy.transform.position = Vector3.zero;

        
        playerObj.transform.position = new Vector3(100f, 0f, 0f);
        typeof(Enemy)
            .GetField("playerInRange", flags)
            .SetValue(enemy, false);

        
        GameObject ground = new GameObject("GroundForRaycast");
        ground.transform.position = new Vector3(0, -1, 0);
        ground.transform.localScale = new Vector3(50, 1, 1);
        var col2D = ground.AddComponent<BoxCollider2D>();

        
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer == -1)
        {
            
            groundLayer = 0;
            enemy.detectLayer = ~0;
        }
        else
        {
            ground.layer = groundLayer;
            enemy.detectLayer = 1 << groundLayer;
        }

        enemy.distance = 2f;
        enemy.detectPoint.position = new Vector3(0, 0, 0);

       
        enemy.SendMessage("Update");
        yield return null;

        
        bool stillFacingLeft = (bool)typeof(Enemy)
            .GetField("facingLeft", flags)
            .GetValue(enemy);

        
        Assert.IsTrue(stillFacingLeft, "Ha a Raycast talajt talál a detectPoint alatt, az enemy-nek nem szabad irányt váltania.");

        Object.Destroy(ground);
    }

}

