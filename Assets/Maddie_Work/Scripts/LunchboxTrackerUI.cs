using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// "What's in my lunchbox?" panel. Each food group has a row of boxes that fill up
// one at a time as you catch that kind of food - it only ever counts up.
public class LunchboxTrackerUI : MonoBehaviour
{
    [System.Serializable]
    public class Row
    {
        public string label;
        public FoodGroup group;
        [Range(0f, 1f)] public float target;   // Eatwell share, only used for the hint
        public Color colour;
        public Image[] boxes;
        public TMP_Text countText;
    }

    [SerializeField] private Row[] rows;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private FoodSpawner spawner;   // used to suggest foods that can actually fall in this scene
    [SerializeField] private Color emptyBox = new Color(0.88f, 0.88f, 0.88f, 1f);
    [SerializeField] private int treatsWarningCount = 2;   // warn about treats once this many are caught
    [SerializeField] private float hintChangeTime = 3f;     // seconds before the hint swaps to the next one

    private int lastTotal = -1;
    private float hintTimer;
    private int hintIndex;

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        // Redraw the boxes when something new has been caught
        if (LunchTracker.GetTotal() != lastTotal)
        {
            Refresh();
        }

        // Cycle through the hints so the advice keeps changing
        hintTimer += Time.deltaTime;
        if (hintTimer >= hintChangeTime)
        {
            hintTimer = 0f;
            hintIndex++;
            ShowHint();
        }
    }

    private void Refresh()
    {
        int total = LunchTracker.GetTotal();
        lastTotal = total;

        foreach (Row row in rows)
        {
            int count = LunchTracker.GetCount(row.group);
            for (int i = 0; i < row.boxes.Length; i++)
            {
                row.boxes[i].color = i < count ? row.colour : emptyBox;
            }
            row.countText.text = count.ToString();
        }

        ShowHint();
    }

    private void ShowHint()
    {
        List<string> hints = GetHints(LunchTracker.GetTotal());
        hintText.text = hints[hintIndex % hints.Count];
    }

    // Every hint that applies right now. The panel shows them one after another.
    private List<string> GetHints(int total)
    {
        List<string> hints = new List<string>();

        if (total == 0)
        {
            hints.Add("Catch some food!");
            return hints;
        }

        if (LunchTracker.GetCount(FoodGroup.Sugary) >= treatsWarningCount)
        {
            hints.Add("Too many treats!");
        }

        bool somethingShort = false;
        foreach (Row row in rows)
        {
            if (row.group == FoodGroup.Sugary)
            {
                continue;
            }
            float share = (float)LunchTracker.GetCount(row.group) / total;
            if (row.target - share <= 0.08f)
            {
                continue;
            }

            somethingShort = true;
            string example = RandomExampleFood(row.group);
            if (example != null)
            {
                hints.Add("Need more " + row.label.ToLower() + "!\nTry " + example + ".");
            }
        }

        if (hints.Count == 0)
        {
            // Short on something that doesn't fall in this scene (e.g. starchy food in the sandwich scene)
            hints.Add(somethingShort ? "Keep going!" : "Great balance!");
        }

        return hints;
    }

    private string RandomExampleFood(FoodGroup group)
    {
        if (spawner == null)
        {
            return null;
        }
        List<string> names = new List<string>();
        foreach (GameObject prefab in spawner.Prefabs)
        {
            Food food = prefab != null ? prefab.GetComponent<Food>() : null;
            if (food != null && food.Group == group)
            {
                names.Add(SpacedName(prefab.name).ToLower());
            }
        }
        return names.Count > 0 ? names[Random.Range(0, names.Count)] : null;
    }

    private string ExampleFood(FoodGroup group)
    {
        if (spawner == null)
        {
            return null;
        }
        foreach (GameObject prefab in spawner.Prefabs)
        {
            Food food = prefab != null ? prefab.GetComponent<Food>() : null;
            if (food != null && food.Group == group)
            {
                return SpacedName(prefab.name).ToLower();
            }
        }
        return null;
    }

    // "CherryTomatoes" -> "Cherry Tomatoes"
    private string SpacedName(string name)
    {
        string result = "";
        for (int i = 0; i < name.Length; i++)
        {
            if (i > 0 && char.IsUpper(name[i]))
            {
                result += " ";
            }
            result += name[i];
        }
        return result.Replace("Filling", "").Trim();
    }
}
