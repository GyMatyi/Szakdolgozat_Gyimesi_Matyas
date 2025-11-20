using NUnit.Framework;
using UnityEngine;
using System.Reflection;
using UnityEngine.TestTools;

public class TestEnemyDetect
{
    private GameObject enemyGO;
    private Enemy enemy;
    private GameObject playerGO;
    private Transform player;
    private GameObject groundGO;

    [SetUp]
    public void Setup()
    {

        LogAssert.ignoreFailingMessages = true;

        enemyGO = new GameObject("Enemy");
        enemy = enemyGO.AddComponent<Enemy>();


        playerGO = new GameObject("Player");
        player = playerGO.transform;
        enemy.player = player;
        
        GameObject detect = new GameObject("DetectPoint");
        detect.transform.SetParent(enemyGO.transform);
        detect.transform.localPosition = Vector3.zero;
        enemy.detectPoint = detect.transform;

        groundGO = new GameObject("Ground");
        groundGO.layer = LayerMask.NameToLayer("Ground"); 
        groundGO.transform.position = new Vector3(0f, -1f, 0f);
        groundGO.AddComponent<BoxCollider2D>();

        enemy.distance = 5f;
        enemy.detectLayer = LayerMask.GetMask("Ground");


        enemy.walkSpeed = 0f;
        enemy.chaseSpeed = 0f;
    }

    [TearDown]
    public void TearDown()
    {
        if (enemyGO != null) Object.DestroyImmediate(enemyGO);
        if (playerGO != null) Object.DestroyImmediate(playerGO);
        if (groundGO != null) Object.DestroyImmediate(groundGO);
    }

    private bool GetPlayerInRange()
    {
        var field = typeof(Enemy).GetField("playerInRange",
            BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.IsNotNull(field, "Nem találom a 'playerInRange' mezõt az Enemy-ben.");
        return (bool)field.GetValue(enemy);
    }

    private void CallEnemyUpdate()
    {
        var method = typeof(Enemy).GetMethod("Update",
            BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.IsNotNull(method, "Nem találom az Enemy.Update metódust reflectionnel.");
        method.Invoke(enemy, null);
    }

    [Test]
    public void Enemy_SetsPlayerInRangeTrue_IfPlayerWithinAttackRange()
    {
        enemy.attackRange = 10f;
        enemy.retrieveDistance = 2.5f;

        
        enemy.transform.position = Vector3.zero;
        player.position = new Vector3(3f, 0f, 0f);

        
        CallEnemyUpdate();

        bool inRange = GetPlayerInRange();
        Assert.IsTrue(inRange,
            "Ha a player támadási távon belül van, a playerInRange-nek true-nak kell lennie.");
    }

    [Test]
    public void Enemy_SetsPlayerInRangeFalse_IfPlayerTooFar()
    {
        enemy.attackRange = 5f;
        enemy.retrieveDistance = 2.5f;

        enemy.transform.position = Vector3.zero;
        
        player.position = new Vector3(20f, 0f, 0f);

        CallEnemyUpdate();

        bool inRange = GetPlayerInRange();
        Assert.IsFalse(inRange,
            "Ha a player jóval az attackRange-en kívül van, a playerInRange-nek false-nak kell lennie.");
    }


}
