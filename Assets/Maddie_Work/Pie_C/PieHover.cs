using UnityEngine;
using UnityEngine.InputSystem;

// Put this on a pie (next to PieChart). Works out which slice the mouse is over
// from the angle between the mouse and the middle of the pie.
public class PieHover : MonoBehaviour
{
    [SerializeField] private ResultsScreen resultsScreen;
    [SerializeField] private bool isPlayerPie = true;

    private PieChart pie;
    private RectTransform rect;
    private bool wasOver = false;
    private FoodGroup lastGroup;

    private void Start()
    {
        pie = GetComponent<PieChart>();
        rect = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (Mouse.current == null || pie == null || resultsScreen == null)
        {
            return;
        }

        Vector2 mouse = Mouse.current.position.ReadValue();

        // Screen Space - Overlay canvas, so no camera is needed (null)
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, mouse, null, out local);

        float radius = rect.rect.width / 2f;
        bool isOver = local.magnitude <= radius && pie.IsEmpty == false;

        if (isOver)
        {
            // Atan2(x, y) gives 0 at the top and goes clockwise, same as the slices
            float angle = Mathf.Atan2(local.x, local.y) * Mathf.Rad2Deg;
            if (angle < 0f)
            {
                angle += 360f;
            }

            FoodGroup group = pie.GetGroupAt(angle / 360f);

            if (wasOver == false || group != lastGroup)
            {
                resultsScreen.ShowTip(group, isPlayerPie);
                AudioManager.PlayHover();
                lastGroup = group;
            }
        }
        else if (wasOver)
        {
            resultsScreen.ShowDefaultTip();
        }

        wasOver = isOver;
    }
}
