using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


[System.Serializable]



public class AdaptiveBossAI : MonoBehaviour
{
    private PlayerBehaviorData memory;
    private float lastAttackOutcomeTime;
    private string lastAttackType = "Unknown";
    private float successRate = 0.5f; // kezdő szint, 50%-os sikerarány

    private Dictionary<string, float> defendSuccessRates = new Dictionary<string, float>()
    {
        { "Meteor", 0.5f },
        { "Snake", 0.5f },
        { "Attack", 0.5f }
    };

    private Dictionary<string, float> attackSuccessRates = new Dictionary<string, float>()
    {
        { "Meteor", 0.5f },
        { "Snake", 0.5f },
        { "Attack", 0.5f }
    };



    void Awake()
    {
        if (PlayerBehaviorTracker.Instance != null)
        {
            memory = PlayerBehaviorTracker.Instance.memory;
        }
        else
        {
            memory = new PlayerBehaviorData();
        }
    }

    void Start()
    {
        if (memory == null && PlayerBehaviorTracker.Instance != null)
            memory = PlayerBehaviorTracker.Instance.memory;

        if (memory == null)
            memory = new PlayerBehaviorData();

        Debug.Log("[AdaptiveBossAI] Initialized with memory data.");
    }
    public float GetDefendSuccessRate(string attackType)
    {
        if (defendSuccessRates.TryGetValue(attackType, out float rate))
            return rate;
        return 0.5f;
    }
    public void UpdateDefendOutcome(string attackType, bool wasUseful)
    {
        if (!defendSuccessRates.ContainsKey(attackType))
            defendSuccessRates[attackType] = 0.5f;

        float current = defendSuccessRates[attackType];
        float target = wasUseful ? 1f : 0f;
        defendSuccessRates[attackType] = Mathf.Lerp(current, target, 0.2f);
        Debug.Log($"[AdaptiveBossAI] Védekezés értékelve: {attackType} → {(wasUseful ? " Hasznos" : "Felesleges")}, új rate = {defendSuccessRates[attackType]:F2}");
    }

  
    public void UpdateAttackOutcome(string attackType, float successValue)
    {
        lastAttackType = attackType;
        lastAttackOutcomeTime = Time.time;
       
        if (!attackSuccessRates.ContainsKey(attackType))
            attackSuccessRates[attackType] = 0.5f;

        float current = attackSuccessRates[attackType];

        /*attackSuccessRates[attackType] = Mathf.Lerp(current, successValue, 0.2f);
        attackSuccessRates[attackType] = newRate;*/

        float newRate = Mathf.Lerp(current, successValue, 0.2f);
        attackSuccessRates[attackType] = newRate;

        //összesített sikerarány újraszámolása
        RecalculateOverallSuccessRate();

        Debug.Log($"[AdaptiveBossAI] Attack '{attackType}' successValue={successValue:F2}, successRate={successRate:F2}");
    }

    private void RecalculateOverallSuccessRate()
    {
        if (attackSuccessRates == null || attackSuccessRates.Count == 0)
        {
            successRate = 0.5f;
            return;
        }

        float sum = 0f;
        int count = 0;

        foreach (var kvp in attackSuccessRates)
        {
            sum += kvp.Value;
            count++;
        }

        successRate = Mathf.Clamp01(sum / Mathf.Max(1, count));
    }

    public float GetAttackSuccessRate(string attackType)
    {
        if (!attackSuccessRates.ContainsKey(attackType))
            return 0.5f; 

        return attackSuccessRates[attackType];
    }


    public float GetSuccessRate()
    {
        return successRate;
    }

    public string GetLastAttackType()
    {
        return lastAttackType;
    }

    public float GetLastAttackTime()
    {
        return lastAttackOutcomeTime;
    }


}
