using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;


public class PlayerController : MonoBehaviour
{

    private bool isJumping = false;
    private bool itsCoin;
    public Rigidbody playerBody;
    private float jumpLength;
    private float Height;
    public int coinCount;
    private string jumpLengthStr;
    public Canvas canvass;
    public GameObject firstPill;
           
    public TextMeshProUGUI timeText;                // Display final time
    public TextMeshProUGUI gemsText;     
    public GameObject endGameCanvas;
    public GameObject currPillar;
    private float touchStartTime;
    private float touchEndTime;
    private float swipeTime;
    private Vector3 touchStartPosition;
    private Vector3 touchCurrentPosition;
    private Vector3 touchEndPosition;
    private Vector2 direction;
    private Vector2 lookDirection;
    private float swipeLength;
    private Vector3 ForwardVector;
    private Vector3 HeightVector;
    private Vector3 lookAtPos;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI lengthTxt;
    private Vector3 startPos;
    private Vector3 tapPosition;
    private Vector3 coinNullPos;
    private Vector3 coinCountPos;
    private Vector3 touchPos;
    public GameObject midGem;
    public GameObject FinalGem;
    public GameObject pillarO;
    public Bar slider;
    public RectTransform numberRectTransform;
    public GameObject numberObject;
    private StartCountdown countdown;
    private CountdownTimer timer;
    public Image greenPanelImage;
    public TextMeshProUGUI winText;
    public float fadeDuration = 1f;
    private CameraMovement cameraMovement;
    

    void Start()
    {

        itsCoin = false;
        startPos = transform.position;
        coinCount = 0;
        coinCountPos = new Vector3(732.78f, 23.92f, 1368.3f);
        coinNullPos = new Vector3(0f, 0f, 0f);
        countdown = FindObjectOfType<StartCountdown>();
        cameraMovement = FindObjectOfType<CameraMovement>();

        timer = FindObjectOfType<CountdownTimer>();

    }

    void Update()
    {

        //locate middle gem to recognize collision
        if (midGem == null)
        {
            GameObject found = GameObject.Find("GEMRED(Clone)");

            if (found != null)
            {
                midGem = found;
                Debug.Log("hi");
            }
        }

        //locate final gem to recognize collision and win
        if (FinalGem == null)
        {
            GameObject foundFinal = GameObject.Find("GEMGREEN(Clone)");

            if (foundFinal != null)
            {
                FinalGem = foundFinal;
            }
        }

        //stop script here when the game has not been started
        if (!countdown.start) return;

        //start recognizing inputs when game has started
        if (countdown.start)
        {

            //when there is a touch
            if (Input.touchCount > 0)
            {

                Touch touch = Input.GetTouch(0);
                touchEndPosition = touch.position;
                touchEndTime = Time.time;
                swipeLength = (touchEndPosition - touchStartPosition).magnitude;
                swipeTime = touchEndTime - touchStartTime;
                direction = (touchEndPosition - touchStartPosition).normalized;
                lookAtPos = new Vector3(transform.position.x + direction.x, transform.position.y, transform.position.z + direction.y);

                //assign jump length number to the position of finger
                Vector2 screenPos = Input.GetTouch(0).position;
                Vector2 anchoredPos;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvass.transform as RectTransform,
                    screenPos,
                    canvass.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvass.worldCamera,
                    out anchoredPos
                );
                numberRectTransform.anchoredPosition = anchoredPos;
                numberObject.SetActive(true);

                if (touch.phase == TouchPhase.Began)
                {
                    touchStartPosition = touch.position;
                    touchStartTime = Time.time;
                }

                if (touch.phase == TouchPhase.Moved)
                {
                    transform.LookAt(lookAtPos);
                    //calculate jump length and height
                    if (direction.y > 0 && isJumping == false)
                    {
                        jumpLength = (1 - swipeTime) * 200;
                        int JLText = ((1 - swipeTime) * 100) < 1 ? 0 : (int)((1 - swipeTime) * 100);
                        //set jump length number to jump length
                        lengthTxt.text = JLText.ToString();
                        Height = (swipeLength / 3);
                        if (Height > 890)
                        {
                            Height = 890;
                        }
                    }
                    jumpLengthStr = ($"{jumpLength / 20}");

                    //set ui height bar value
                    slider.setHeight(Height);
                }

                if (touch.phase == TouchPhase.Ended)
                {
                    numberObject.SetActive(false);

                    if (direction.y > 0 && isJumping == false)
                    {
                        //calculate jump length and height
                        jumpLength = (1 - swipeTime) * 200;
                        if (jumpLength < 0)
                        {
                            jumpLength = 0;
                        }
                        ForwardVector = new Vector3(direction.x, 0.0f, direction.y);
                        Height = (swipeLength / 3);
                        if (Height > 890)
                        {
                            Height = 890;
                        }
                        transform.LookAt(lookAtPos);
                        //jump with jump length and height
                        jumping();
                    }
                }
            }


            //restart when player falls
            if (transform.position.y < -25)
            {
                Reset();
            }

        }



    }
    
    private void Reset()
    {
        transform.position = startPos;
        isJumping = false;
        currPillar = firstPill;
        slider.setHeight(0);
        cameraMovement.Reset();
    }

    private void OnTriggerExit(Collider collider)
    {
        isJumping = true;
    }

    private void OnTriggerEnter(Collider collider)
    {
        slider.setHeight(0);
    }

    private void OnTriggerStay(Collider collider)
    {

        if (collider.gameObject == midGem)
        {
            coinCount++;
            itsCoin = true;
            Destroy(midGem);
            coinText.text = coinCount.ToString();
        }

        if (collider.gameObject == FinalGem)
        {
            countdown.start = false;
            coinCount += 2;
            itsCoin = true;
            Destroy(FinalGem);
            coinText.text = coinCount.ToString();
            StartCoroutine(FadeInWinPanel());
        }

        if (!itsCoin)
        {
            GameObject hit = collider.attachedRigidbody ? collider.attachedRigidbody.gameObject : collider.gameObject;

            float pillarTop = collider.bounds.max.y;
            float playerBottom = GetComponent<Collider>().bounds.min.y;
            bool onTop = playerBottom >= pillarTop - 0.02f;

            if (!onTop || Mathf.Abs(playerBody.velocity.y) > 0.05f) return;

            

            if (hit == currPillar || hit == firstPill)
            {
                
                if (isJumping)
                    playerBody.AddForce((-ForwardVector).normalized * 30f, ForceMode.Acceleration);

                isJumping = false;
                return;
            }

            currPillar = hit;

            if (isJumping)
                playerBody.AddForce((-ForwardVector).normalized * 30f, ForceMode.Acceleration);

            isJumping = false;
        }

        itsCoin = false;
    }







    void jumping()
    {
        playerBody.AddForce(ForwardVector.normalized * jumpLength);
        playerBody.AddForce(transform.up * Height);

    }

    IEnumerator FadeInWinPanel()
    {
        greenPanelImage.gameObject.SetActive(true);
        winText.gameObject.SetActive(true);

        Color panelColor = greenPanelImage.color;
        Color textColor = winText.color;
        panelColor.a = 0;
        textColor.a = 0;

        greenPanelImage.color = panelColor;
        winText.color = textColor;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float normalizedTime = t / fadeDuration;

            panelColor.a = Mathf.Lerp(0, 0.5f, normalizedTime);
            textColor.a = Mathf.Lerp(0, 1f, normalizedTime);

            greenPanelImage.color = panelColor;
            winText.color = textColor;



            yield return null;
        }
        StartCoroutine(ShowEndGameAfterDelay());
    }

    private IEnumerator ShowEndGameAfterDelay()
    {
        yield return new WaitForSeconds(3f); 

        int rounded = Mathf.CeilToInt(timer.timeRemaining);
        UserData.UpdateGems(coinCount+UserData.gems);
        UserData.AddWin();

        timeText.text = $":{90-rounded}";
        gemsText.text = $"{coinCount}";

        endGameCanvas.SetActive(true);

        
    }

}
