using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class Test_PlayerHeart
{

    [UnityTest]
    public IEnumerator HeartPickup_DoesNotIncreaseAboveThree_PlayMode()
    {
        
        LogAssert.ignoreFailingMessages = true;

       
        GameObject playerGO = new GameObject("Player");
        Player player = playerGO.AddComponent<Player>();
        player.enabled = false;

        
        var hpField = typeof(Player).GetField("maxHealth",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
        hpField.SetValue(player, 3);

        
        GameObject heart = new GameObject("Heart");
        heart.tag = "Heart";

        
        GameObject child = new GameObject("Child");
        child.transform.SetParent(heart.transform);
        child.AddComponent<Animator>();

      

        
        BoxCollider2D col = heart.AddComponent<BoxCollider2D>();

        
        try
        {
            
            player.SendMessage("OnTriggerEnter2D", col, SendMessageOptions.DontRequireReceiver);
        }
        catch (System.Exception)
        {
            
        }

        
        yield return null;

        int hpAfter = (int)hpField.GetValue(player);

        
        Assert.AreEqual(3, hpAfter,
            "Ha a játékos már 3 HP-n van, a Heart pickup nem növelheti tovább az életerőt.");

        
        UnityEngine.Object.Destroy(playerGO);
        UnityEngine.Object.Destroy(heart);
    }

    [UnityTest]
    public IEnumerator HeartPickup_IncreasesHealth_IfBelowMax_PlayMode()
    {
        LogAssert.ignoreFailingMessages = true;

        GameObject playerGO = new GameObject("Player");
        Player player = playerGO.AddComponent<Player>();
        player.enabled = false;

        var hpField = typeof(Player).GetField("maxHealth",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
        // induló HP = 2
        hpField.SetValue(player, 2);

        GameObject heart = new GameObject("Heart");
        heart.tag = "Heart";

        GameObject child = new GameObject("Child");
        child.transform.SetParent(heart.transform);
        child.AddComponent<Animator>();

        BoxCollider2D col = heart.AddComponent<BoxCollider2D>();

        try
        {
            player.SendMessage("OnTriggerEnter2D", col, SendMessageOptions.DontRequireReceiver);
        }
        catch (System.Exception)
        {
        }

        yield return null;

        int hpAfter = (int)hpField.GetValue(player);

        
        Assert.AreEqual(3, hpAfter,
            "Ha a játékos 3 alatt van (pl. 2 HP), a Heart pickupnak 1-gyel növelnie kell az életerőt.");

        UnityEngine.Object.Destroy(playerGO);
        UnityEngine.Object.Destroy(heart);
    }
}