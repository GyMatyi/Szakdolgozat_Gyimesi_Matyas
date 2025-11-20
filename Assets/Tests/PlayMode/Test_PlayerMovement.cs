using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class Test_PlayerMovement
{

    private GameObject playerObj;
    private Player player;
    private Rigidbody2D rb;

    [SetUp]
    public void Setup()
    {
        
        playerObj = new GameObject("Player");
        rb = playerObj.AddComponent<Rigidbody2D>();
        player = playerObj.AddComponent<Player>();

        
        playerObj.AddComponent<Animator>();

        
        Player.inputEnabled = true;

        
        var gp = new GameObject("GroundCheck");
        typeof(Player).GetField("groundCheckPoint",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(player, gp.transform);

        
        typeof(Player).GetField("rb",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(player, rb);

        
        player.enabled = false;
    }

    [UnityTest]
    public IEnumerator Player_Moves_Right()
    {
        float before = playerObj.transform.position.x;

        
        typeof(Player).GetField("movement",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(player, 1f);

        
        player.SendMessage("FixedUpdate");

        yield return new WaitForFixedUpdate();

        float after = playerObj.transform.position.x;
        Assert.Greater(after, before);
    }

    [UnityTest]
    public IEnumerator Player_Jumps()
    {
        rb.gravityScale = 0;

        float before = rb.velocity.y;

        
        typeof(Player).GetField("isGround",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(player, true);

        
        player.enabled = true;
        player.SendMessage("Jump");
        player.enabled = false;

        yield return new WaitForFixedUpdate();

        float after = rb.velocity.y;
        Assert.Greater(after, before);
    }

}
