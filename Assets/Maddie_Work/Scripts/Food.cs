using UnityEngine;

public class Food : MonoBehaviour
{
    [SerializeField] private float destroyBelowY = -6f;
    [SerializeField] private FoodGroup foodGroup;

    // Colour of the layer this food adds to the sandwich (leave alpha at 0 to use the food group colour)
    [SerializeField] private Color fillingColour = new Color(0f, 0f, 0f, 0f);

    public FoodGroup Group
    {
        get { return foodGroup; }
    }

    public Color FillingColour
    {
        get { return fillingColour; }
    }

    void Update()
    {
        if (transform.position.y < destroyBelowY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Basket"))
        {
            Debug.Log("Caught " + name);
            LunchTracker.Add(foodGroup);
            AudioManager.PlayCatch();
            Destroy(gameObject);
        }
    }
}
