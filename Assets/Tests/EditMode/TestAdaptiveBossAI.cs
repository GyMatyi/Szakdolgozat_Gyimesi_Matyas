using NUnit.Framework;
using UnityEngine;

public class TestAdaptiveBossAI
{
    private GameObject bossGO;
    private AdaptiveBossAI ai;

    [SetUp]
    public void Setup()
    {
        bossGO = new GameObject("BossAI_Test");
        ai = bossGO.AddComponent<AdaptiveBossAI>();
    }

    [TearDown]
    public void TearDown()
    {
        if (bossGO != null)
            Object.DestroyImmediate(bossGO);
    }

    [Test]
    public void UpdateAttackOutcome_IncreasesSuccessRateForType()
    {
        string type = "Meteor";

        float before = ai.GetAttackSuccessRate(type);

        
        ai.UpdateAttackOutcome(type, 1f);
        ai.UpdateAttackOutcome(type, 1f);

        float after = ai.GetAttackSuccessRate(type);

        Assert.Greater(after, before,
            "A Meteor támadás sikerességi arányának nõnie kell, ha sikeres támadásokat jegyzünk fel.");
        Assert.GreaterOrEqual(after, 0f);
        Assert.LessOrEqual(after, 1f);
    }

    [Test]
    public void UpdateDefendOutcome_ChangesDefendSuccessRate()
    {
        string type = "Attack";

        float before = ai.GetDefendSuccessRate(type);

        
        ai.UpdateDefendOutcome(type, true);

        float after = ai.GetDefendSuccessRate(type);

        Assert.GreaterOrEqual(after, 0f);
        Assert.LessOrEqual(after, 1f);

        
        if (before == 0f)
            Assert.Greater(after, 0f, "Ha korábban nem volt adat, egy sikeres védekezésnek növelnie kell a defend rátát.");
    }

    [Test]
    public void OverallSuccessRate_ChangesWithMixedOutcomes()
    {
        float before = ai.GetSuccessRate();

        
        ai.UpdateAttackOutcome("Meteor", 1f);
        ai.UpdateAttackOutcome("Snake", 0.3f);

        float after = ai.GetSuccessRate();

        Assert.Greater(after, before,
            "Az összesített sikerességi ráta nem maradhat 0, miután támadás eredményeket vettünk fel.");
        Assert.GreaterOrEqual(after, 0f);
        Assert.LessOrEqual(after, 1f);
    }
}
