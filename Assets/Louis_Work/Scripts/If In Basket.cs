using UnityEngine;

public class IfInBasket : MonoBehaviour
{
    public float Fruit;
    public float Carbs;
    public float Protein;
    public float Dairy;
    public float Sugar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Fruit = 0f;
        Debug.Log("Fruit");
        Carbs = 0f;
        Protein = 0f;
        Dairy = 0f;
        Sugar = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //if (other.CompareTag("Fruit"))
        //{
        //    Fruit++;
        //    PlayerPrefs.SetFloat("Fruit", Fruit);
        //}

        //if (other.CompareTag("Carbs"))
        //{
        //    Carbs++;
        //    PlayerPrefs.SetFloat("Carbs", Fruit);
        //}

        //if (other.CompareTag("Protein"))
        //{
        //    Protein++;
        //    PlayerPrefs.SetFloat("Protein", Fruit);
        //}

        //if (other.CompareTag("Dairy"))
        //{
        //    Dairy++;
        //    PlayerPrefs.SetFloat("Dairy", Fruit);
        //}

        //if (other.CompareTag("Sugar"))
        //{
        //    Sugar++;
        //    PlayerPrefs.SetFloat("Sugar", Fruit);
        //}

        if (other.CompareTag("Fruit") && CompareTag("Basket"))
        {
            Fruit++;
            PlayerPrefs.SetFloat("Fruit", Fruit);
            Debug.Log("Fruit is " + Fruit);
        }

        if (other.CompareTag("Carbs") && CompareTag("Basket"))
        {
            Carbs++;
            PlayerPrefs.SetFloat("Carbs", Carbs);
            Debug.Log("Carbs are " + Carbs);
        }

        if (other.CompareTag("Protein") && CompareTag("Basket"))
        {
            Protein++;
            PlayerPrefs.SetFloat("Protein", Protein);
            Debug.Log("Protein is " + Protein);
        }

        if (other.CompareTag("Dairy") && CompareTag("Basket"))
        {
            Dairy++;
            PlayerPrefs.SetFloat("Dairy", Dairy);
            Debug.Log("Dairy is " + Dairy);
        }

        if (other.CompareTag("SUGAH") && CompareTag("Basket"))
        {
            Sugar++;
            PlayerPrefs.SetFloat("Sugar", Sugar);
            Debug.Log("Sugars are " + Sugar);
        }
    }
}
