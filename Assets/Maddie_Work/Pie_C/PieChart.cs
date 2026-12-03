using UnityEngine;
using UnityEngine.UI;

public class PieChart : MonoBehaviour
{
    [Header("Where the numbers come from")]
    [SerializeField] private bool useLunchTracker = false;

    // Used when useLunchTracker is off (the Eatwell target pie).
    // Order matches the FoodGroup enum: FruitVeg, Starchy, Protein, Dairy, OilsSpreads, Sugary
    [SerializeField] private float[] fixedValues = { 39f, 37f, 12f, 8f, 1f, 3f };

    [Header("Testing")]
    // Only used when you press Play in ResultsScene directly (not coming from the main menu)
    [SerializeField] private bool useTestCountsIfEmpty = true;
    [SerializeField] private int[] testCounts = { 2, 1, 1, 1, 0, 2 };

    private Image[] slices;
    private float[] shares = new float[LunchTracker.GroupCount];
    private bool isEmpty = true;

    public bool IsEmpty
    {
        get { return isEmpty; }
    }

    // Awake runs before Start, so ResultsScreen can read the shares in its own Start
    private void Awake()
    {
        slices = GetComponentsInChildren<Image>();

        if (slices.Length != LunchTracker.GroupCount)
        {
            Debug.LogWarning(name + " has " + slices.Length + " slices but needs " + LunchTracker.GroupCount);
            return;
        }

        Draw(GetValues());
    }

    private float[] GetValues()
    {
        float[] values = new float[LunchTracker.GroupCount];

        if (useLunchTracker == false)
        {
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = fixedValues[i];
            }
            return values;
        }

        for (int i = 0; i < values.Length; i++)
        {
            values[i] = LunchTracker.GetCount((FoodGroup)i);
        }

        bool testingSceneOnItsOwn = LunchTracker.RoundStarted == false;
        if (LunchTracker.GetTotal() == 0 && useTestCountsIfEmpty && testingSceneOnItsOwn)
        {
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = testCounts[i];
            }
        }

        return values;
    }

    private void Draw(float[] values)
    {
        float total = 0f;
        for (int i = 0; i < values.Length; i++)
        {
            total += values[i];
        }

        isEmpty = total <= 0f;
        float start = 0f;

        for (int i = 0; i < slices.Length; i++)
        {
            float share = 0f;
            if (total > 0f)
            {
                share = values[i] / total;
            }

            shares[i] = share;
            slices[i].fillAmount = share;
            slices[i].rectTransform.localEulerAngles = new Vector3(0f, 0f, -start * 360f);

            start += share;
        }
    }

    // Share of a group, from 0 to 1
    public float GetShare(FoodGroup group)
    {
        return shares[(int)group];
    }

    // Which slice is at this point around the circle (0 = top, 0.5 = bottom, going clockwise)
    public FoodGroup GetGroupAt(float aroundCircle)
    {
        float start = 0f;
        int lastWithFood = 0;
        for (int i = 0; i < shares.Length; i++)
        {
            if (shares[i] <= 0f)
            {
                continue;
            }

            lastWithFood = i;
            start += shares[i];
            if (aroundCircle < start)
            {
                return (FoodGroup)i;
            }
        }
        return (FoodGroup)lastWithFood;
    }
}
