using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CountdownTimer : MonoBehaviour
{
    public GameObject player;
    public Image redPanelImage; 
    public TextMeshProUGUI loseText; 
    public float fadeDuration = 1f;
    private TextMeshProUGUI TimerText;
    public bool timerOver = false;
    public float timeRemaining = 89f;
    private StartCountdown countdown;
    public TextMeshProUGUI endCanvasHeader;  
    public TextMeshProUGUI timeText;              
    public TextMeshProUGUI gemsText; 
    public GameObject endGameCanvas;
    

    void Start()
    {
        countdown = FindObjectOfType<StartCountdown>();
        TimerText = GetComponent<TextMeshProUGUI>();
        UpdateDisplay(timeRemaining);
    }

    void Update()
    {
        if (countdown.start)
        {
            if (timeRemaining > 1)
            {
                timeRemaining -= Time.deltaTime;
                UpdateDisplay(timeRemaining);
            }
            else
            {
                timeRemaining = 0;
                timerOver = true;
                UpdateDisplay(timeRemaining);
                StartCoroutine(FadeInLosePanel());
                countdown.start = false;
            }
        }
    }

    IEnumerator FadeInLosePanel()
    {


        redPanelImage.gameObject.SetActive(true);
        loseText.gameObject.SetActive(true);

        Color panelColor = redPanelImage.color;
        Color textColor = loseText.color;
        panelColor.a = 0;
        textColor.a = 0;

        redPanelImage.color = panelColor;
        loseText.color = textColor;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float normalizedTime = t / fadeDuration;

            panelColor.a = Mathf.Lerp(0, 0.5f, normalizedTime);
            textColor.a = Mathf.Lerp(0, 1f, normalizedTime);    

            redPanelImage.color = panelColor;
            loseText.color = textColor;



            yield return null;
        }
        StartCoroutine(ShowEndGameAfterDelay());
    }

    private IEnumerator ShowEndGameAfterDelay()
    {
        yield return new WaitForSeconds(3f); 

        int rounded = Mathf.CeilToInt(timeRemaining);
        UserData.UpdateGems(player.GetComponent<PlayerController>().coinCount+UserData.gems);

        timeText.text = $":{90-rounded}";
        gemsText.text = $"{player.GetComponent<PlayerController>().coinCount}";
        endCanvasHeader.text = "You Lose!";
        endGameCanvas.SetActive(true);

        
    }

    void UpdateDisplay(float time)
    {
        int seconds = Mathf.FloorToInt(time);
        TimerText.text = seconds.ToString();
    }
}
