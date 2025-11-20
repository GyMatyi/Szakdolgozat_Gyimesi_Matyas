using NUnit.Framework;
using UnityEngine;
using System;
using System.Reflection;
using UnityEngine.TestTools;

public class Test_PlayerHealth
{
    private GameObject playerGO;
    private Player player;

    

    [SetUp]
    public void Setup()
    {

        LogAssert.ignoreFailingMessages = true;
        
        playerGO = new GameObject("Player");
        player = playerGO.AddComponent<Player>();

        // induló HP = 3
        SetPrivateField(player, "maxHealth", 3);

        
        
    }

    [TearDown]
    public void TearDown()
    {
        if (playerGO != null) UnityEngine.Object.DestroyImmediate(playerGO);
    
    }

    
    private T GetPrivateField<T>(object instance, string fieldName)
    {
        var field = instance.GetType().GetField(fieldName,
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
        if (field == null)
            Assert.Fail($"Nem találom a '{fieldName}' mezőt a {instance.GetType().Name}-ben.");
        return (T)field.GetValue(instance);
    }

    private void SetPrivateField(object instance, string fieldName, object value)
    {
        var field = instance.GetType().GetField(fieldName,
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
        if (field == null)
            Assert.Fail($"Nem találom a '{fieldName}' mezőt a {instance.GetType().Name}-ben.");
        field.SetValue(instance, value);
    }

    

    [Test]
    public void PlayerTakeDamage_DecreasesHealth()
    {
        
        SetPrivateField(player, "maxHealth", 3);

        try
        {
            player.PlayerTakeDamage(1, player.transform, ignoreShield: true);
        }
        catch (NullReferenceException)
        {
            
        }

        int hp = GetPrivateField<int>(player, "maxHealth");
        Assert.AreEqual(2, hp, "1 sebzés után az életerőnek 3-ról 2-re kell csökkennie.");
    }

    [Test]
    public void PlayerHealth_DoesNotGoBelowZero()
    {
        // kezdeti HP = 1
        SetPrivateField(player, "maxHealth", 1);

        try
        {
            player.PlayerTakeDamage(1, player.transform, ignoreShield: true);
            player.PlayerTakeDamage(1, player.transform, ignoreShield: true);
        }
        catch (NullReferenceException)
        {
            
        }

        int hp = GetPrivateField<int>(player, "maxHealth");
        Assert.AreEqual(0, hp, "Az életerőnek nem szabad 0 alá mennie.");
    }

    
}
