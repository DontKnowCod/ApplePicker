using UnityEngine;

public class AppleSpawner : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject branchPrefab;        // assign a Branch prefab (rare)
    public float baseSpawnInterval = 1.0f; // base rate
    [HideInInspector] public float spawnInterval;
    public float spawnXMin = -7f;
    public float spawnXMax = 7f;
    public float spawnY = 6f;
    public float initialDelay = 1f;
    public float branchChance = 0.08f; // 8% chance to spawn a branch (rare)

    private float timer;

    void Start()
    {
        timer = initialDelay;
        spawnInterval = baseSpawnInterval;
    }

    void Update()
    {
        // respect pause via Time.timeScale
        if (Time.timeScale == 0f) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnObject();
            timer = spawnInterval;
        }
    }

    void SpawnObject()
    {
        float x = Random.Range(spawnXMin, spawnXMax);
        Vector3 pos = new Vector3(x, spawnY, 0f);

        // branch spawns rarely
        if (branchPrefab != null && Random.value < branchChance)
            Instantiate(branchPrefab, pos, Quaternion.identity);
        else
            Instantiate(applePrefab, pos, Quaternion.identity);
    }

    // Called by GameController when round changes to increase difficulty
    public void SetRound(int round)
    {
        // make spawn faster each round (tune these numbers as you like)
        spawnInterval = Mathf.Max(0.25f, baseSpawnInterval - (round - 1) * 0.2f);
        // optionally tweak branch chance per round
        branchChance = Mathf.Max(0.03f, 0.08f - (round - 1) * 0.01f);
    }
}
