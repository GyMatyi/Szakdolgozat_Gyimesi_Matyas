using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;


public class Test_Boss1
{
    private Boss1 boss;
    private GameObject bossObj;

    private GameObject playerObj;

    private GameObject minTeleportGO;
    private GameObject maxTeleportGO;

    private GameObject meteorPrefab;
    private GameObject snakePrefab;

    private Transform[] phase3Points;

    [SetUp]
    public void Setup()
    {
        LogAssert.ignoreFailingMessages = true; 

        
        bossObj = new GameObject("Boss");
        boss = bossObj.AddComponent<Boss1>();

        
        //boss.animator = bossObj.AddComponent<Animator>();

        
        playerObj = new GameObject("Player");
        boss.player = playerObj.transform;
        playerObj.transform.position = new Vector3(0, 0, 0);

        
        minTeleportGO = new GameObject("MinTeleport");
        maxTeleportGO = new GameObject("MaxTeleport");
        minTeleportGO.transform.position = new Vector3(-5f, 0f, 0f);
        maxTeleportGO.transform.position = new Vector3(5f, 0f, 0f);

        
        SetPrivateField(boss, "minTeleportPoint", minTeleportGO.transform);
        SetPrivateField(boss, "maxTeleportPoint", maxTeleportGO.transform);
        SetPrivateField(boss, "minDistanceFromPlayer", 1f);
        SetPrivateField(boss, "canTeleport", true);

        
        phase3Points = new Transform[3];
        for (int i = 0; i < 3; i++)
        {
            var p = new GameObject("Phase3Point_" + i);
            p.transform.position = new Vector3(-3 + i * 3, 0f, 0f); // -3,0,3
            phase3Points[i] = p.transform;
        }
        boss.phase3Points = phase3Points;

        
        meteorPrefab = new GameObject("MeteorPrefab");
        
        meteorPrefab.AddComponent<BoxCollider2D>();
        boss.meteorPrefab = meteorPrefab;

        
        snakePrefab = new GameObject("SnakePrefab");
        boss.snakePrefab = snakePrefab;

        
        boss.levelMode = Boss1.LevelMode.Level3;

        
        boss.enabled = false;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(bossObj);
        Object.DestroyImmediate(playerObj);
        Object.DestroyImmediate(minTeleportGO);
        Object.DestroyImmediate(maxTeleportGO);

        if (meteorPrefab != null) Object.DestroyImmediate(meteorPrefab);
        if (snakePrefab != null) Object.DestroyImmediate(snakePrefab);

        if (phase3Points != null)
        {
            foreach (var t in phase3Points)
            {
                if (t != null) Object.DestroyImmediate(t.gameObject);
            }
        }
    }


    [UnityTest]
    public IEnumerator Boss_TeleportAfterAttack_ChangesPositionWithinBounds()
    {
        
        boss.transform.position = new Vector3(0f, 0f, 0f);
        playerObj.transform.position = new Vector3(0f, 0f, 0f);

        float beforeX = boss.transform.position.x;

        
        yield return boss.StartCoroutine("TeleportAfterAttack");

        float afterX = boss.transform.position.x;

        
        Assert.AreNotEqual(beforeX, afterX, "Teleport után nem maradhat ugyanazon az X pozíción.");

        
        float minX = minTeleportGO.transform.position.x - 0.01f;
        float maxX = maxTeleportGO.transform.position.x + 0.01f;

        Assert.GreaterOrEqual(afterX, minX, "Teleport pozíciója a minTeleportPoint bal oldalára került.");
        Assert.LessOrEqual(afterX, maxX, "Teleport pozíciója a maxTeleportPoint jobb oldalára került.");
    }

  
    [UnityTest]
    public IEnumerator Boss_ShootMeteor_SpawnsMeteorPrefab()
    {
        boss.levelMode = Boss1.LevelMode.Level3; // külön is biztosítjuk
        boss.transform.position = Vector3.zero;
        playerObj.transform.position = new Vector3(2f, 0f, 0f);

        int before = Object.FindObjectsOfType<GameObject>().Length;

        // privát ShootMeteorAtPlayer meghívása
        boss.SendMessage("ShootMeteorAtPlayer");

        // várjuk meg, míg az Instantiate tényleg létrejön
        yield return null;

        int after = Object.FindObjectsOfType<GameObject>().Length;

        Assert.Greater(after, before, "Meteor támadás után legalább egy új GameObjectnek (meteor) létre kell jönnie.");
    }


    [UnityTest]
    public IEnumerator Boss_SpawnSnake_CreatesSnakePrefab()
    {
        boss.transform.position = Vector3.zero;
        playerObj.transform.position = new Vector3(0f, 0f, 0f);

        int before = Object.FindObjectsOfType<GameObject>().Length;

        
        boss.SendMessage("SpawnSnake");

        yield return null;

        int after = Object.FindObjectsOfType<GameObject>().Length;

        Assert.Greater(after, before, "Snake támadás után új kígyó prefabnak kell létrejönnie.");
    }


    [UnityTest]
    public IEnumerator Boss_TeleportPhase3_MovesToPhasePoint()
    {
        

        boss.transform.position = Vector3.zero;

        
        MethodInfo mi = typeof(Boss1).GetMethod("TeleportPhase3",
            BindingFlags.NonPublic | BindingFlags.Instance);

        IEnumerator routine = (IEnumerator)mi.Invoke(boss, new object[] { false });

        // végigfuttatjuk a coroutine-t, hogy a WaitForSeconds is lefusson
        while (routine.MoveNext())
        {
            yield return routine.Current;
        }

        Vector3 pos = boss.transform.position;

        bool isAtPhasePoint =
            Vector3.Distance(pos, phase3Points[1].position) < 0.01f ||
            Vector3.Distance(pos, phase3Points[2].position) < 0.01f;

        Assert.IsTrue(isAtPhasePoint,
            "Phase3 teleportnak a fázispontok egyikére kell vinnie a bosst (1. vagy 2. index).");
    }

    
    private void SetPrivateField(object target, string fieldName, object value)
    {
        var field = target.GetType().GetField(fieldName,
            BindingFlags.NonPublic | BindingFlags.Instance);
        field.SetValue(target, value);
    }
}
