using UnityEngine;
using TMPro;

public class ResultsScreen : MonoBehaviour
{
    [SerializeField] private PieChart playerPie;
    [SerializeField] private PieChart targetPie;
    [SerializeField] private TMP_Text tipText;
    [SerializeField] private TMP_Text scoreText;

    private readonly string[] groupNames =
    {
        "Fruit & veg",
        "Starchy foods",
        "Protein",
        "Dairy",
        "Oils & spreads",
        "Sugary treats"
    };

    private readonly string[] moreTips =
    {
        "Try adding an apple or some carrot sticks.",
        "Try adding bread, potatoes, pasta or rice.",
        "Try adding eggs, beans or fish.",
        "Try adding milk, cheese or yoghurt.",
        "A little bit of spread is fine.",
        ""
    };

    private readonly string[] lessTips =
    {
        "Fruit and veg is great, but add some starchy food too.",
        "Swap some of it for fruit and veg.",
        "Swap some of it for fruit and veg.",
        "One dairy snack is plenty.",
        "You only need a tiny bit.",
        "Have these less often, and in small amounts."
    };

    private string defaultTip = "Hover over a slice to see how each food group compares!";

    private void Start()
    {
        if (playerPie.IsEmpty)
        {
            scoreText.text = "Your lunchbox was empty!";
            defaultTip = "You didn't catch any food. Press Play Again to try again!";
        }
        else
        {
            scoreText.text = "Balance score: " + GetScore() + "/100";
        }

        ShowDefaultTip();
    }

    // 100 = exactly matches the Eatwell guide. Take away half of the total difference.
    private int GetScore()
    {
        float difference = 0f;
        for (int i = 0; i < LunchTracker.GroupCount; i++)
        {
            FoodGroup group = (FoodGroup)i;
            difference += Mathf.Abs(Percent(playerPie, group) - Percent(targetPie, group));
        }
        return Mathf.Clamp(Mathf.RoundToInt(100f - difference / 2f), 0, 100);
    }

    private int Percent(PieChart pie, FoodGroup group)
    {
        return Mathf.RoundToInt(pie.GetShare(group) * 100f);
    }

    public void ShowDefaultTip()
    {
        tipText.text = defaultTip;
    }

    public void ShowTip(FoodGroup group, bool isPlayerPie)
    {
        int i = (int)group;
        int you = Percent(playerPie, group);
        int target = Percent(targetPie, group);

        if (isPlayerPie == false)
        {
            tipText.text = "Eatwell guide: about " + target + "% of what you eat should be " + groupNames[i].ToLower() + ".";
            return;
        }

        string tip = groupNames[i] + ": " + you + "% of your lunch (aim for about " + target + "%). ";

        if (Mathf.Abs(you - target) <= 5)
        {
            tip += "That's about right!";
        }
        else if (you < target)
        {
            tip += "Not enough. " + moreTips[i];
        }
        else
        {
            tip += "Too much. " + lessTips[i];
        }

        tipText.text = tip;
    }
}
