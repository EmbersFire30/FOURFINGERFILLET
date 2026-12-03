using UnityEngine;

public class ScoreCalc : MonoBehaviour
{
    public float scorePercent;
    public float Fruit;
    public float Carbs;
    public float Protein;
    public float Dairy;
    public float Sugar;
    public bool isbalanced;

    public bool FB;
    public bool CB;
    public bool PB;
    public bool DB;
    public bool SB;

    AudioSource WinSource;
    [SerializeField] ParticleSystem VictoryParticle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WinSource = GameObject.Find("WinAudio").GetComponent<AudioSource>();
        VictoryParticle = GameObject.Find("Victory Particle System").GetComponent<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        if (scorePercent <= 0f)
        {
            scorePercent = 0f;
        }
    }

    public void Variables()
    {
        if (Fruit == 2f)
        {
            FB = true;
            //scorePercent += 30f;
        }
        else if (Fruit < 2f || Fruit > 2f)
        {
            FB = false;
            //scorePercent -= 30f;
        }

        if (Carbs == 1f)
        {
            CB = true;
            //scorePercent += 30f;
        }
        else if (Carbs < 1f || Carbs > 1f)
        {
            CB = false;
            //scorePercent -= 30f;
        }

        if (Protein == 2f)
        {
            PB = true;
            //scorePercent += 20f;
        }
        else if (Protein < 2f || Protein > 2f)
        {
            PB = false;
            //scorePercent -= 20f;
        }

        if (Dairy == 1f)
        {
            DB = true;
            //scorePercent += 15f;
        }
        else if (Dairy < 1f || Dairy > 1f)
        {
            DB = false;
            //scorePercent -= 15f;
        }

        if (Sugar == 1f)
        {
            SB = true;
            //scorePercent += 5f;
        }
        else if (Sugar < 1f || Sugar > 1f)
        {
            SB = false;
            //scorePercent -= 5f;
        }

        if (FB && CB && PB && DB && SB)
        {
            isbalanced = true;
            WinSource.Play();
            VictoryParticle.Play();
        }
        else
        {
            isbalanced = false;
        }

        //else if (scorePercent >= 101f || scorePercent <= 99f)
        //{
        //    isbalanced = false;
        //}
    }
}
