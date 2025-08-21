using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;
using System.Linq;


public class TutPlayerController : MonoBehaviour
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
    public Bar slider;
    public RectTransform numberRectTransform;
    public GameObject numberObject;
    public float fadeDuration = 1f;
    private TutManager tutManager;
    private CameraMovement cameraMovement;

    private int step;
    public GameObject[] pillars = new GameObject[3];

    void Start()
    {
        step = 1;
        itsCoin = false;
        startPos = transform.position;
        coinCount = 0;
        coinCountPos = new Vector3(732.78f, 23.92f, 1368.3f);
        coinNullPos = new Vector3(0f, 0f, 0f);

        tutManager = FindObjectOfType<TutManager>();

        cameraMovement = FindObjectOfType<CameraMovement>();

    }

    void Update()
    {

        if (tutManager.touch == true && tutManager.inStep == false)
        {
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
        }
            

            //restart when player falls
            if (transform.position.y < -25)
            {
                Reset();
            }


    }


    private void Reset()
    {
        transform.position = startPos;
        isJumping = false;
        currPillar = firstPill;
        slider.setHeight(0);
        tutManager.StopSwiping();
        cameraMovement.Reset();
    }

    private void OnTriggerExit(Collider collider)
    {
        isJumping = true;
    }

    private void OnTriggerStay(Collider collider)
    {

        //add 1 to players coins when colliding with middle gem
        if (collider.gameObject == midGem)
        {
            if (step == 3)
            {
                tutManager.LandedOnPillar(collider.gameObject);
                coinCount++;
                itsCoin = true;
                Destroy(midGem);
                coinText.text = coinCount.ToString();
                step++;
            }
        }

        //add 2 to players coins and end game when colliding with final gem
        if (collider.gameObject == FinalGem)
        {
            if (step == 4)
            {
                tutManager.LandedOnPillar(collider.gameObject);
                coinCount += 2;
                itsCoin = true;
                Destroy(FinalGem);
                coinText.text = coinCount.ToString();
            }
            
        }

        if (!itsCoin)
        {
            if (step > 3 || pillars.Take(step + 1).Contains(collider.gameObject))
            {
                GameObject hit = collider.attachedRigidbody ? collider.attachedRigidbody.gameObject : collider.gameObject;

                // 1) Must be on TOP of the pillar
                float pillarTop = collider.bounds.max.y;
                float playerBottom = GetComponent<Collider>().bounds.min.y;
                bool onTop = playerBottom >= pillarTop - 0.02f;       // small tolerance

                // 2) Vertical motion must be ~0 (ignore sideways)
                if (!onTop || Mathf.Abs(playerBody.velocity.y) > 0.05f) return;

                // --- Landed (works even if you never left the trigger) ---
                slider.setHeight(0);

                // if it's the same pillar (or first), just reset jump gate
                if (hit == currPillar || hit == firstPill)
                {
                    if (isJumping)
                        playerBody.AddForce((-ForwardVector).normalized * 30f, ForceMode.Acceleration);

                    isJumping = false;
                    return;
                }

                // new pillar
                currPillar = hit;

                if (isJumping)
                    playerBody.AddForce((-ForwardVector).normalized * 30f, ForceMode.Acceleration);

                isJumping = false;
                tutManager.LandedOnPillar(hit);

                if (step < 3)
                {
                    if (collider.gameObject == pillars[step])
                    {
                        step++;
                    }
                }
                
            }
            else
            {
                Reset();
            }

            
        }

        //reset itscoin
        itsCoin = false;
    }


     

        


    void jumping()
    {
        //add force to player when jumping
        playerBody.AddForce(ForwardVector.normalized * jumpLength);
        playerBody.AddForce(transform.up * Height);

    }


}
