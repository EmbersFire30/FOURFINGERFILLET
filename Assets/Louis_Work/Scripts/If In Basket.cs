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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fruit"))
        {
            Fruit++;
            PlayerPrefs.SetFloat("Fruit", Fruit);
        }

        if (other.CompareTag("Carbs"))
        {
            Carbs++;
            PlayerPrefs.SetFloat("Carbs", Fruit);
        }

        if (other.CompareTag("Protein"))
        {
            Protein++;
            PlayerPrefs.SetFloat("Protein", Fruit);
        }

        if (other.CompareTag("Dairy"))
        {
            Dairy++;
            PlayerPrefs.SetFloat("Dairy", Fruit);
        }

        if (other.CompareTag("Sugar"))
        {
            Sugar++;
            PlayerPrefs.SetFloat("Sugar", Fruit);
        }
    }
}
