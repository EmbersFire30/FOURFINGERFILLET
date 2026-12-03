using UnityEngine;

public enum FoodGroup
{
    FruitVeg,
    Starchy,
    Protein,
    Dairy,
    OilsSpreads,
    Sugary
}

public static class LunchTracker
{
    public const int GroupCount = 6;

    private static int[] counts = new int[GroupCount];

    // True once a game has been started from the main menu.
    // Lets the results screen tell "really caught nothing" apart from "testing the scene on its own".
    public static bool RoundStarted { get; private set; }

    public static void Add(FoodGroup group)
    {
        counts[(int)group]++;
        Debug.Log("Added " + group + ". Total now: " + counts[(int)group]);
    }

    public static int GetCount(FoodGroup group)
    {
        return counts[(int)group];
    }

    public static int GetTotal()
    {
        int total = 0;
        for (int i = 0; i < GroupCount; i++)
        {
            total += counts[i];
        }
        return total;
    }

    public static void ResetCounts()
    {
        counts = new int[GroupCount];
        RoundStarted = true;
    }
}
