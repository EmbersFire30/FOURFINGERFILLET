using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class FoodSpawnerLS : MonoBehaviour
{
    public float Fruit;
    public float Carbs;
    public float Protein;
    public float Dairy;
    public float Sugar;

    public GameObject FruitPrefab;
    public Transform FruitSpawn;

    public GameObject CarbPrefab;
    public Transform CarbSpawn;

    public GameObject ProteinPrefab;
    public Transform ProteinSpawn;

    public GameObject DairyPrefab;
    public Transform DairySpawn;

    public GameObject SugarPrefab;
    public Transform SugarSpawn;


    [SerializeField] List<float> Fruits = new List<float>();

    [SerializeField] List<float> Carb = new List<float>();

    [SerializeField] List<float> Proteins = new List<float>();

    [SerializeField] List<float> Dairies = new List<float>();

    [SerializeField] List<float> Sugars = new List<float>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Fruit = PlayerPrefs.GetFloat("Fruit");
        Debug.Log("Fruit");
        Carbs = PlayerPrefs.GetFloat("Carbs");
        Protein = PlayerPrefs.GetFloat("Protein");
        Dairy = PlayerPrefs.GetFloat("Dairy");
        Sugar = PlayerPrefs.GetFloat("Sugar");

        Fruits.Add(Fruit);

        Carb.Add(Carbs);

        Proteins.Add(Protein); 
        
        Dairies.Add(Dairy);

        Sugars.Add(Sugar);

        foreach (var f in Fruits)
        {
            var F = Instantiate(FruitPrefab, FruitSpawn.position, FruitSpawn.rotation);
        }

        foreach (var C in Carb)
        {
            var c = Instantiate(CarbPrefab, CarbSpawn.position, CarbSpawn.rotation);
        }

        foreach (var p in Proteins)
        {
            var P = Instantiate(ProteinPrefab, ProteinSpawn.position, ProteinSpawn.rotation);
        }

        foreach (var d in Dairies)
        {
            var D = Instantiate(DairyPrefab, DairySpawn.position, DairySpawn.rotation);
        }

        foreach (var s in Sugars)
        {
            var S = Instantiate(SugarPrefab, SugarSpawn.position, SugarSpawn.rotation);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
