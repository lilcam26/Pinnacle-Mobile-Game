using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class TutManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject[] steps = new GameObject[10];
    public Image panel;
    public GameObject[] pillars = new GameObject[4];

    public bool touch = false;
    public bool inStep = true;
    int step = 0;
    private bool swiping = false;
    public RectTransform fingerSwipe;
    private Coroutine swipeLoop;

    public GameObject tap;
    private RectTransform popup;
    private float StartX;




    void Start()
    {
        popup = steps[0].GetComponent<RectTransform>();
        StartX = popup.anchoredPosition.x;
        touch = false;
        inStep = true;
        step = 0;

        StartCoroutine(AnimatePopUp());
    }

    void Update()
    {


        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            if (touch && inStep)
            {
                StartCoroutine(AnimatePopOut());
            }
        }

            
    }

    // --- Core flow ---

    private IEnumerator AnimatePopUp()
    {
        inStep = true;
        touch = false;

        steps[step].SetActive(true);
        StartCoroutine(FadePanel(panel, panel.color.a, .7f, 0.5f));
        yield return StartCoroutine(MoveRight(steps[step]));
        panel.color = new Color(0, 0, 0, .7f);

        touch = true;
    }
    private IEnumerator AnimatePopOut()
    {
        
        touch = false;

        if (step == 9)
        {
            FinishTutorial();
        }

        yield return StartCoroutine(MoveRight(steps[step]));
        steps[step].SetActive(false);

        if (step == 5 || step == 7 || step == 8)
        {
            StartCoroutine(FadePanel(panel, panel.color.a, 0f, 0.5f));
            inStep = false;
            touch = true;
        }

        step++;

        if (step < 6)
        {
            StartCoroutine(AnimatePopUp());
        }
        else if (step == 7)
        {
            StartSwiping();
            inStep = false;
            touch = true;
        }
        

    }

    public void LandedOnPillar(GameObject whichPill)
    {

        if (whichPill == pillars[0])
        {
            if (step == 6)
            {
                inStep = true;
                StartCoroutine(AnimatePopUp());
            }
            else StartSwiping();
        }
        else if (whichPill == pillars[1])
        {
            StopSwiping();
            if (step == 7) StartCoroutine(AnimatePopUp());
        }
        else if (whichPill == pillars[2])
        {
            if (step == 8) StartCoroutine(AnimatePopUp());
        }
        else if (whichPill == pillars[3]) 
        {
            StartCoroutine(AnimatePopUp());
        }
    }







    // --- Helpers ---nm
    private IEnumerator FadePanel(Image img, float from, float to, float dur)
    {
        Color c = img.color;
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / dur);
            img.color = new Color(c.r, c.g, c.b, a);
            yield return null;
        }
        img.color = new Color(c.r, c.g, c.b, to);
    }
    private IEnumerator MoveRight(GameObject g) 
    { 
        RectTransform popup = g.GetComponent<RectTransform>();
        Vector2 startPos = popup.anchoredPosition;
        Vector2 endPos = startPos + new Vector2(-(StartX) , 0);
        float elapsed = 0f;

        while (elapsed < .5f)
        {
            popup.anchoredPosition = Vector2.Lerp(startPos, endPos, elapsed / .5f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        popup.anchoredPosition = endPos;
    }

    public void StartSwiping()
    {
        fingerSwipe.localScale = new Vector3(1.3f, 1.3f, 1.3f);
        StartCoroutine(FadePanel(panel, panel.color.a, .4f, 0.5f));
        fingerSwipe.anchoredPosition = new Vector2(34, 600);
        if (swipeLoop != null) StopCoroutine(swipeLoop); 
        tap.SetActive(true);
        swiping = true;
        swipeLoop = StartCoroutine(SwipeAnimationLoop());
    }

    public void StopSwiping()
    {
        StartCoroutine(FadePanel(panel, panel.color.a, 0f, 0.5f));
        tap.SetActive(false);
        swiping = false;
        if (swipeLoop != null)
        {
            StopCoroutine(swipeLoop);
            swipeLoop = null;
        }
    }

    private IEnumerator SwipeAnimationLoop()
    {
        Vector2 startPos = fingerSwipe.anchoredPosition;
        Vector3 startScale = fingerSwipe.localScale;

        while (swiping)
        {
            // 1. Scale to 0.8 and move up by 80
            Vector2 pos1 = startPos + new Vector2(0, 80);
            Vector3 scale1 = startScale * 0.7f;
            yield return StartCoroutine(Animate(fingerSwipe, startPos, pos1, startScale, scale1, 0.6f));

            // 2. Move up 600 in 1.5s
            Vector2 pos2 = startPos + new Vector2(0, 1200);
            yield return StartCoroutine(Animate(fingerSwipe, pos1, pos2, scale1, scale1, 0.55f));

            // 3. Return to start instantly (or animate back if you want smooth return)
            fingerSwipe.anchoredPosition = startPos;
            fingerSwipe.localScale = startScale;
        }
    }

    // Helper animation coroutine
    private IEnumerator Animate(RectTransform fingerSwipe, Vector2 startPos, Vector2 endPos, Vector3 startScale, Vector3 endScale, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            fingerSwipe.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            fingerSwipe.localScale = Vector3.Lerp(startScale, endScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        fingerSwipe.anchoredPosition = endPos;
        fingerSwipe.localScale = endScale;
    }
   
   
   
    void FinishTutorial()
    {
        if (!UserData.hasPlayed)
        {
            UserData.UpdateGems(3);
            UserData.UpdateHasPlayed();
        }
        
        SceneManager.LoadScene("Home");
    }
}