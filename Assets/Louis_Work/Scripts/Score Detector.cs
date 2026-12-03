using UnityEngine;

public class ScoreDetector : MonoBehaviour
{

    public ScoreCalc Score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Score = GameObject.Find("ScoreObject").GetComponent<ScoreCalc>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fruit"))
        {
            Score.Fruit += 1f;
            Score.Variables();
            Debug.Log("I'M HERE!!!!!!!!!!!!!!!!!");
        }
        
        if (other.CompareTag("Carbs"))
        {
            Score.Carbs += 1f;
            Score.Variables();
        }

        if (other.CompareTag("Protein"))
        {
            Score.Protein += 1f;
            Score.Variables();
        }

        if (other.CompareTag("Dairy"))
        {
            Score.Dairy += 1f;
            Score.Variables();
        }

        if (other.CompareTag("SUGAH"))
        {
            Score.Sugar += 1f;
            Score.Variables();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Fruit"))
        {
            Score.Fruit -= 1f;
            Score.Variables();
        }

        if (other.CompareTag("Carbs"))
        {
            Score.Carbs -= 1f;
            Score.Variables();
        }

        if (other.CompareTag("Protein"))
        {
            Score.Protein -= 1f;
            Score.Variables();
        }

        if (other.CompareTag("Dairy"))
        {
            Score.Dairy -= 1f;
            Score.Variables();
        }

        if (other.CompareTag("SUGAH"))
        {
            Score.Sugar -= 1f;
            Score.Variables();
        }
    }
}
