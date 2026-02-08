using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;


public enum Difficulty
{ 
    easy,
    medium,
    hard
}

public class ThreeStepSlider : MonoBehaviour
{
    public Slider slider;
    public Difficulty diff = Difficulty.easy;
    public Image fillImage,handleImage;
    public float colorTransitionSpeed = 5f;
    public TextMeshProUGUI difficultyText;
    public RawImage backgroundImage;
    private Color targetColor;
    private Coroutine colorRoutine;

    private void Start()
    {
        slider.onValueChanged.AddListener(SnapSlider);
        SnapSlider(slider.value);
    }

    void SnapSlider(float value)
    {
        float snappedValue;

        if (value < 0.25f)
        {
            snappedValue = 0f;
            targetColor = Color.green;
            
            diff = Difficulty.easy; difficultyText.text = "easy";
        }
        else if (value < 0.75f)
        {
            snappedValue = 0.5f;
            targetColor = Color.blue;
         
            diff = Difficulty.medium; difficultyText.text = "medium";
        }
        else
        {
            snappedValue = 1f;
            targetColor = Color.red;
           
            diff = Difficulty.hard; difficultyText.text = "hard";
        }
        SetDifficulty();
        slider.SetValueWithoutNotify(snappedValue);

        // Start smooth color transition
        if (colorRoutine != null)
            StopCoroutine(colorRoutine);

        colorRoutine = StartCoroutine(SmoothColorChange());
    }

    IEnumerator SmoothColorChange()
    {
        Color startColor = fillImage.color;
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * colorTransitionSpeed;
            fillImage.color = Color.Lerp(startColor, targetColor, t);
            handleImage.color = Color.Lerp(startColor, targetColor, t);
            backgroundImage.color = Color.Lerp(startColor,targetColor, t);
            yield return null;
        }

        fillImage.color = targetColor;
    }

    private void SetDifficulty()
    {
        if(diff == Difficulty.easy)
        {
            PlayerPrefs.SetString("AIDifficulty", "Easy");
        }else if(diff == Difficulty.medium)
        {
            PlayerPrefs.SetString("AIDifficulty", "Medium");
        }else if (diff == Difficulty.hard)
        {
            PlayerPrefs.SetString("AIDifficulty", "Hard");
        }
        PlayerPrefs.Save();
    }

    public void PlayBot()
    {
        SceneManager.LoadScene("AI");
    }

    public void PlayFriend()
    {
        SceneManager.LoadScene("pvp");
    }

    public void PlayTrial()
    {
        SceneManager.LoadScene("trials");
    }
}
