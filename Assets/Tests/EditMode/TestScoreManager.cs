using NUnit.Framework;
using UnityEngine;
using System.Reflection;

public class TestScoreManager
{
    private GameObject scoreGO;
    private ScoreManager scoreManager;

    [SetUp]
    public void Setup()
    {
        
        PlayerPrefs.DeleteAll();

        scoreGO = new GameObject("ScoreManager");
        scoreManager = scoreGO.AddComponent<ScoreManager>();

        
        var instField = typeof(ScoreManager).GetField("instance",
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        if (instField != null)
        {
            instField.SetValue(null, scoreManager);
        }
    }

    [TearDown]
    public void TearDown()
    {
        if (scoreGO != null)
            Object.DestroyImmediate(scoreGO);
        PlayerPrefs.DeleteAll();
    }

    
    private int GetScoreValue()
    {
        
        var field = typeof(ScoreManager).GetField("score",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (field != null)
        {
            return (int)field.GetValue(scoreManager);
        }

        
        var prop = typeof(ScoreManager).GetProperty("CurrentScore",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (prop != null)
        {
            return (int)prop.GetValue(scoreManager);
        }

        Assert.Fail("Nem találok olyan mezõt / property-t a ScoreManagerben, ami a pontszámot tárolja (pl. 'score' vagy 'CurrentScore').");
        return 0;
    }

    [Test]
    public void AddScore_IncreasesScoreValue()
    {
        
        scoreManager.AddScore(100);
        scoreManager.AddScore(50);

        
        int value = GetScoreValue();
        Assert.AreEqual(150, value, "Az AddScore(100) + AddScore(50) után 150 pontnak kell lennie.");
    }

    [Test]
    public void AddScore_UpdatesHighScore_InPlayerPrefs()
    {
        
        scoreManager.AddScore(200);

        
        int stored = PlayerPrefs.GetInt("HighScore", 0);

        Assert.AreEqual(200, stored,
            "Ha az aktuális pont meghaladja a HighScore-t, a ScoreManagernek PlayerPrefs-be is mentenie kell az új csúcsot.");
    }
}
