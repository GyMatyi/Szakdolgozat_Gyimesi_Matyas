using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class PlayerBehaviorTracker : MonoBehaviour
{
    public static PlayerBehaviorTracker Instance { get; private set; }

    public PlayerBehaviorData memory;  // A tényleges adatstruktúra
    private float lastPlayerActionTime;

    [Header("Distance check")]
    public Transform playerTransform;
    public Transform bossTransform;
    public float learningRange = 12f; // mennyi távolságon belül tanuljon (állítható Inspectorban)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Ha még nem volt memória, hozzunk létre újat
        if (memory == null)
            memory = new PlayerBehaviorData();

        LoadMemoryFromPrefs();
    }

    private void OnEnable()
    {
        // Feliratkozunk a sceneváltás eseményre
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(ReassignReferencesAfterSceneLoad());
    }

    private IEnumerator ReassignReferencesAfterSceneLoad()
    {
        // várunk 1 frame-et, hogy minden új objektum létrejöjjön
        yield return null;

        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName.Contains("Menu") || sceneName.Contains("Victory"))
        {
            yield break; // kilép, nem keres semmit, nem logol
        }

        playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        bossTransform = GameObject.FindGameObjectWithTag("Boss")?.transform;

        if (playerTransform != null && bossTransform != null)
            Debug.Log($"[BehaviorTracker] ✅ References refreshed for scene: {SceneManager.GetActiveScene().name}");
        else
            Debug.LogWarning($"[BehaviorTracker] ⚠️ Missing refs after scene load ({SceneManager.GetActiveScene().name})");
    }


    private void Start()
    {
        if (playerTransform == null)
            playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (bossTransform == null)
            bossTransform = GameObject.FindGameObjectWithTag("Boss")?.transform;
    }

    private void Update()
    {
        
        if (playerTransform == null)
            playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (bossTransform == null)
            bossTransform = GameObject.FindGameObjectWithTag("Boss")?.transform;
    }

  
    public void RecordPlayerAttack()
    {
        if (!IsWithinLearningRange()) return;

        float weight = GetDistanceWeight();
        memory.RecordPlayerActionWeighted("Attack", weight);
        lastPlayerActionTime = Time.time;
    }

    

   
    public void RecordPlayerDefend()
    {

        if (!IsWithinLearningRange()) return;

        float weight = GetDistanceWeight();
        memory.RecordPlayerActionWeighted("Defend", weight);
        lastPlayerActionTime = Time.time;
    }

    /*public void RecordReactionTime(float bossAttackTime)
    {
        float reactionTime = Time.time - bossAttackTime;
        memory.RecordReactionTime(reactionTime);
    }*/

    private float GetDistanceWeight()
    {
        if (playerTransform == null || bossTransform == null) return 1f;
        float dist = Vector2.Distance(playerTransform.position, bossTransform.position);
        if (dist < learningRange) return 1f;
        if (dist < learningRange * 2f) return 0.5f;
        return 0.2f; // messze van → kisebb súly
    }

    public void SaveMemoryToPrefs()
    {
        PlayerPrefs.SetFloat("AttackShare", memory.GetAttackShareCombat());
        PlayerPrefs.SetFloat("DefendShare", memory.GetDefendShareCombat());
        PlayerPrefs.SetFloat("AvgReaction", memory.averageReactionTime);
        PlayerPrefs.SetInt("TotalSamples", memory.GetCombatSamples());
        PlayerPrefs.Save();

        Debug.Log($"[Memory Saved] Att={memory.GetAttackShareCombat():F2}, Def={memory.GetDefendShareCombat():F2}, Samples={memory.GetCombatSamples()}");
    }

    public void LoadMemoryFromPrefs()
    {
        float attackShare = PlayerPrefs.GetFloat("AttackShare", 0.5f);
        float defendShare = PlayerPrefs.GetFloat("DefendShare", 0.5f);
        float avgReaction = PlayerPrefs.GetFloat("AvgReaction", 0.8f);
        int samples = PlayerPrefs.GetInt("TotalSamples", 0);

        if (memory == null)
            memory = new PlayerBehaviorData();

        memory.attackCount = Mathf.RoundToInt(samples * attackShare);
        memory.defendCount = Mathf.RoundToInt(samples * defendShare);
        memory.averageReactionTime = avgReaction;

        Debug.Log($"[Memory Loaded] Att={attackShare:F2}, Def={defendShare:F2}, Samples={samples}");
    }

    private bool IsWithinLearningRange()
    {
        if (playerTransform == null || bossTransform == null) return true; // ha nincs referencia, inkább engedje
        float distance = Vector2.Distance(playerTransform.position, bossTransform.position);
        return distance <= learningRange;
    }

    public void ResetMemory()
    {
        memory = new PlayerBehaviorData();
        PlayerPrefs.DeleteKey("AttackShare");
        PlayerPrefs.DeleteKey("DefendShare");
        PlayerPrefs.DeleteKey("AvgReaction");
        PlayerPrefs.DeleteKey("TotalSamples");
        PlayerPrefs.Save();

        Debug.Log("[Memory Reset] All saved behavioral data cleared.");
    }
}

