using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UIElements;

public class RoundTimer : MonoBehaviour
{
    [SerializeField] private float roundLength = 30f;
    [SerializeField] private string nextSceneName = "SandwichScene";
    [SerializeField] private TMP_Text timerText;
    Scene CurrentScene;

    private float timeLeft;
    private bool hasEnded = false;

    private void Start()
    {
        timeLeft = roundLength;
        CurrentScene = SceneManager.GetActiveScene();
    }

    private void Update()
    {
        if (hasEnded)
        {
            return;
        }

        timeLeft -= Time.deltaTime;

        if (timerText != null)
        {
            timerText.text = Mathf.CeilToInt(Mathf.Max(timeLeft, 0f)).ToString();
        }

        if (timeLeft <= 0f)
        {
            hasEnded = true;

            SceneManager.LoadScene("Main Scene");

            //The Following is if we include the sandwich scene:
            //if (CurrentScene.name == "SandwichScene")
            //{
            //    SceneManager.LoadScene("Main Scene");
            //}
            //else
            //{
            //    SceneManager.LoadScene(nextSceneName);
            //}
        }
    }
}