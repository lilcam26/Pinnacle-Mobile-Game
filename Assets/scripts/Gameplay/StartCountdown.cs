using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class StartCountdown : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    public Image backgroundImage;
    public bool start;
    public float numberFadeTime = 0.5f;
    public float delayBetween = 0.3f;
    public float popScale = 1.5f;
    public float popDuration = 0.15f;
    public float finalFadeOutTime = 0.5f;

    private void Start()
    {
        StartCoroutine(CountdownRoutine());
    }

    IEnumerator CountdownRoutine()
    {
        string[] sequence = { "3", "2", "1", "Go!" };

        foreach (string value in sequence)
        {
            countdownText.text = value;
            countdownText.alpha = 0;
            countdownText.rectTransform.localScale = Vector3.one;

            yield return StartCoroutine(PopText());

            yield return StartCoroutine(FadeTextIn());

            yield return new WaitForSeconds(delayBetween);

            yield return StartCoroutine(FadeTextOut());
        }

        yield return StartCoroutine(FadeOutEverything());


    }

    IEnumerator PopText()
    {
        float elapsed = 0f;
        Vector3 start = Vector3.one;
        Vector3 peak = Vector3.one * popScale;

        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / popDuration;
            countdownText.rectTransform.localScale = Vector3.Lerp(start, peak, t);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / popDuration;
            countdownText.rectTransform.localScale = Vector3.Lerp(peak, start, t);
            yield return null;
        }
    }

    IEnumerator FadeTextIn()
    {
        float t = 0f;
        while (t < numberFadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(t / numberFadeTime);
            countdownText.alpha = alpha;
            yield return null;
        }
    }

    IEnumerator FadeTextOut()
    {
        float t = 0f;
        while (t < numberFadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(1 - t / numberFadeTime);
            countdownText.alpha = alpha;
            yield return null;
        }
    }

    IEnumerator FadeOutEverything()
    {
        float t = 0f;
        Color bgStart = backgroundImage.color;
        Color bgEnd = new Color(bgStart.r, bgStart.g, bgStart.b, 0f);
        Color textStart = countdownText.color;
        Color textEnd = new Color(textStart.r, textStart.g, textStart.b, 0f);

        while (t < finalFadeOutTime)
        {
            t += Time.deltaTime;
            float alpha = t / finalFadeOutTime;

            backgroundImage.color = Color.Lerp(bgStart, bgEnd, alpha);
            countdownText.color = Color.Lerp(textStart, textEnd, alpha);
            yield return null;
        }

        countdownText.gameObject.SetActive(false);
        backgroundImage.gameObject.SetActive(false);

        start = true;
        UserData.AddLoss();
    }
}
