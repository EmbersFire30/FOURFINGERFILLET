using System.Collections.Generic;
using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] foodPrefabs;
    [SerializeField] private float spawnInterval = 2.2f;   // time between waves
    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;

    [Header("Waves - a few foods at once so the player has to choose")]
    [SerializeField] private int minPerWave = 2;
    [SerializeField] private int maxPerWave = 3;
    [SerializeField] private float minGap = 2.2f;          // space between foods in the same wave
    [SerializeField] private float heightStagger = 0.6f;   // so a wave isn't a perfectly flat line

    [Header("Favouring - nudges the odds, never forces them")]
    // Extra chance for food groups the lunchbox is short on (compared with the Eatwell guide)
    [SerializeField] private float needBoost = 6f;
    // Extra chance for foods that haven't fallen much yet
    [SerializeField] private float newFoodBoost = 1.5f;
    // Eatwell shares in FoodGroup order: FruitVeg, Starchy, Protein, Dairy, OilsSpreads, Sugary
    [SerializeField] private float[] eatwellShares = { 0.39f, 0.37f, 0.12f, 0.08f, 0.01f, 0.03f };

    [Header("Keep food away from a UI panel (e.g. the lunchbox tracker)")]
    [SerializeField] private RectTransform keepClearOf;
    [SerializeField] private float clearMargin = 1f;

    private float timer;
    private int[] timesSpawned;

    public GameObject[] Prefabs
    {
        get { return foodPrefabs; }
    }

    private void Start()
    {
        timesSpawned = new int[foodPrefabs.Length];
        timer = spawnInterval - 0.5f; // first wave arrives quickly
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnWave();
        }
    }

    void SpawnWave()
    {
        if (foodPrefabs.Length == 0) return;

        int count = Random.Range(minPerWave, maxPerWave + 1);
        float right = GetMaxX();
        List<float> usedX = new List<float>();
        List<FoodGroup> usedGroups = new List<FoodGroup>();

        for (int n = 0; n < count; n++)
        {
            float x;
            if (!FindFreeX(right, usedX, out x))
            {
                break; // no room left in this wave
            }

            int index = PickFood(usedGroups);
            usedX.Add(x);
            usedGroups.Add(GroupOf(index));
            timesSpawned[index]++;

            Vector3 spawnPos = new Vector3(x, transform.position.y + Random.Range(0f, heightStagger), 0f);
            Instantiate(foodPrefabs[index], spawnPos, Quaternion.identity);
        }
    }

    // Two-step weighted pick so a group with lots of foods (like fruit & veg) doesn't take over:
    // 1) pick a food group - groups the lunchbox is short on are more likely, groups already in
    //    this wave are less likely, so the player gets a real choice
    // 2) pick a food from that group - foods that haven't fallen much yet are more likely
    // Every food can still come up, the odds are only nudged.
    private int PickFood(List<FoodGroup> groupsInWave)
    {
        int total = LunchTracker.GetTotal();

        // Step 1: food group
        float[] groupWeights = new float[LunchTracker.GroupCount];
        float groupSum = 0f;
        for (int g = 0; g < groupWeights.Length; g++)
        {
            FoodGroup group = (FoodGroup)g;
            if (!HasFoodIn(group))
            {
                continue;
            }

            float share = total > 0 ? (float)LunchTracker.GetCount(group) / total : 0f;
            float shortBy = Mathf.Max(0f, eatwellShares[g] - share);
            float weight = 1f + shortBy * needBoost;

            if (groupsInWave.Contains(group))
            {
                weight *= 0.3f;
            }

            groupWeights[g] = weight;
            groupSum += weight;
        }
        FoodGroup chosen = (FoodGroup)Roll(groupWeights, groupSum);

        // Step 2: food within that group
        float[] foodWeights = new float[foodPrefabs.Length];
        float foodSum = 0f;
        for (int i = 0; i < foodPrefabs.Length; i++)
        {
            if (GroupOf(i) != chosen)
            {
                continue;
            }
            foodWeights[i] = 1f + newFoodBoost / (1f + timesSpawned[i]);
            foodSum += foodWeights[i];
        }
        return Roll(foodWeights, foodSum);
    }

    private int Roll(float[] weights, float sum)
    {
        float roll = Random.Range(0f, sum);
        int last = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            if (weights[i] <= 0f)
            {
                continue;
            }
            last = i;
            roll -= weights[i];
            if (roll <= 0f)
            {
                return i;
            }
        }
        return last;
    }

    private bool HasFoodIn(FoodGroup group)
    {
        for (int i = 0; i < foodPrefabs.Length; i++)
        {
            if (GroupOf(i) == group)
            {
                return true;
            }
        }
        return false;
    }

    private FoodGroup GroupOf(int index)
    {
        Food food = foodPrefabs[index] != null ? foodPrefabs[index].GetComponent<Food>() : null;
        return food != null ? food.Group : FoodGroup.FruitVeg;
    }

    private bool FindFreeX(float right, List<float> usedX, out float x)
    {
        for (int attempt = 0; attempt < 20; attempt++)
        {
            x = Random.Range(minX, right);
            bool clear = true;
            foreach (float other in usedX)
            {
                if (Mathf.Abs(other - x) < minGap)
                {
                    clear = false;
                    break;
                }
            }
            if (clear)
            {
                return true;
            }
        }
        x = 0f;
        return false;
    }

    // Right-most spawn point. If there's a panel on the right of the screen,
    // stop before its left edge so nothing falls behind it.
    private float GetMaxX()
    {
        if (keepClearOf == null || Camera.main == null)
        {
            return maxX;
        }

        // On a Screen Space - Overlay canvas, the corners are already in screen pixels
        Vector3[] corners = new Vector3[4];
        keepClearOf.GetWorldCorners(corners);
        float panelLeftScreen = corners[0].x;

        float panelLeftWorld = Camera.main.ScreenToWorldPoint(new Vector3(panelLeftScreen, 0f, 0f)).x;
        return Mathf.Max(minX, Mathf.Min(maxX, panelLeftWorld - clearMargin));
    }
}
