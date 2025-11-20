using System;
using UnityEngine;

[Serializable]

public class PlayerBehaviorData
{
    // Alap statisztikák
    public int attackCount;
    public int defendCount;
    //public int moveCount;

    public int totalActions; // minden eddigi játékos akció (összesítve)
    public float averageReactionTime;
    private float totalReactionTime;
    private int reactionSamples;
    public float lastAttackTimestamp = 0f;
    public bool attackedDuringBossDefend = false;


    public PlayerBehaviorData()
    {
        attackCount = 0;
        defendCount = 0;
        //moveCount = 0;
        totalActions = 0;
        averageReactionTime = 0f;
        totalReactionTime = 0f;
        reactionSamples = 0;
       
    }
    

    public void RecordPlayerActionWeighted(string actionType, float weight)
    {

        int w = Mathf.Max(1, Mathf.RoundToInt(weight)); // a float súlyt egészre kerekítjük
        
        switch (actionType)
        {
            case "Attack":
                attackCount += w;
                break;
            case "Defend":
                defendCount += w;
                break;
            /*case "Move":
                moveCount += w;
                break;*/
            default:
                Debug.LogWarning($"[PlayerBehaviorData] Unknown weighted action: {actionType}");
                break;
        }

        totalActions += w;
    } 



    // Reakcióidő rögzítése (pl. a boss támadása után, amikor a player visszatámad)
    public void RecordReactionTime(float elapsed)
    {
        if (elapsed < 0.3f) return;
        float delta = Mathf.Clamp(elapsed, 0f, 3f);
        totalReactionTime += delta;
        reactionSamples++;
        averageReactionTime = totalReactionTime / Mathf.Max(1, reactionSamples);
    }

    // Player viselkedések rögzítése
    public void RecordAttack()
    {
        attackCount++;
        lastAttackTimestamp = Time.time;
        totalActions++;
    }

    public void RecordDefend()
    {
        defendCount++;
        totalActions++;
    }

    /*public void RecordMove()
    {
        moveCount++;
        totalActions++;
    }*/

    // Arányok kiszámítása fuzzy logikához
    /*public float GetAttackRatio()
    {
        return (float)(attackCount + 1) / (float)(GetTotalActions() + 3); // Laplace-simítás
    }

    public float GetDefendRatio()
    {
        return (float)(defendCount + 1) / (float)(GetTotalActions() + 3);
    }

    public float GetMoveRatio()
    {
        return (float)(moveCount + 1) / (float)(GetTotalActions() + 3);
    }

    public int GetTotalActions()
    {
        return Mathf.Max(1, attackCount + defendCount + moveCount);
    }*/

    // Külön támadás/védekezés arány (csak a harci adatokra)
    public int GetCombatSamples()
    {
        return Mathf.Max(1, attackCount + defendCount);
    }

    public float GetAttackShareCombat()
    {
        int total = GetCombatSamples();
        return (float)attackCount / total;
    }

    public float GetDefendShareCombat()
    {
        int total = GetCombatSamples();
        return (float)defendCount / total;
    }

    // Fuzzy logika felejtés
    public void DecayMemory(float decayFactor = 0.7f)
    {
        attackCount = Mathf.RoundToInt(attackCount * decayFactor);
        defendCount = Mathf.RoundToInt(defendCount * decayFactor); 
        totalActions = Mathf.RoundToInt(totalActions * decayFactor);

        //totalReactionTime *= decayFactor;
        //reactionSamples = Mathf.Max(1, Mathf.RoundToInt(reactionSamples * decayFactor));

        // újraátlagolás
        
        /*if (reactionSamples > 0 && totalReactionTime > 0f)
        {
            averageReactionTime = totalReactionTime / reactionSamples;
        }*/
            
    }

   
}
    
