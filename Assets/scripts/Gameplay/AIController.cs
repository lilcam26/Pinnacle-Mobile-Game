using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;

public class AIController : MonoBehaviour
{ 
    public float fadeDuration = 1f;
    public Image redPanelImage; 
    public TextMeshProUGUI loseText; 
    private Vector3 startPos;
    public Rigidbody aiBody;
    public float baseJumpForce = 200f;
    public float baseHeight = 500f;
    public float jumpDelay = 1.2f;
    public float maxJumpDistance = 2f;
    public GameObject startingPillar;
    private GameObject currentPillar;
    private GameObject FinalPillar;
    private GameObject[] allPillars;
    public GameObject FinalGem;
    private bool isJumping = false;
    private StartCountdown countdown;
    private List<Vector3> pillarPositions = new List<Vector3>();
    private bool hasFallen;
    private float nextJumpTime = 3f;  
    public TextMeshProUGUI endCanvasHeader;  
    public TextMeshProUGUI timeText;              
    public TextMeshProUGUI gemsText; 
    public GameObject endGameCanvas;
    private CountdownTimer timer;

    private PlayerController player;

    void Start()
    {
        timer = FindObjectOfType<CountdownTimer>();
        player = FindObjectOfType<PlayerController>();
        hasFallen = false;
        startPos = transform.position;
        currentPillar = startingPillar;
        pillarPositions.Add(currentPillar.transform.position);
        countdown = FindObjectOfType<StartCountdown>();

        allPillars = GameObject.FindGameObjectsWithTag("Pillar");
        for (int i = 0;i<9;i++)
        {
            if (allPillars[i] != startingPillar)
            {
                pillarPositions.Add(allPillars[i].transform.position);
            }
        }

        FinalPillar = allPillars[10];

        

    }

    void Update()
    {

        if (transform.position.y < -30)
        {
            transform.position = startPos;
            isJumping = false;
            currentPillar = startingPillar;
            hasFallen = true;
            nextJumpTime = 0;

        }

        if (!countdown.start || isJumping) return;

        if (FinalGem == null)
        {
            FinalGem = GameObject.FindGameObjectsWithTag("Gem")[0];
        }

        if (Time.time >= nextJumpTime)
        {
            Vector3 target = FindBestNextPillarPos();
            JumpToPosition(target);
            nextJumpTime = Time.time + UnityEngine.Random.Range(2f, 4f); 
        }

    }

    private void JumpToPosition(Vector3 target)
{
    isJumping = true;

    transform.LookAt(target);
    Vector3 start = transform.position;
    float gravity = Mathf.Abs(Physics.gravity.y);
    float timeToTarget = 2.0f;

    (var forward, var upward) = CalculateJumpForces(start, target, gravity, timeToTarget);

    aiBody.AddForce(forward, ForceMode.Impulse);
    aiBody.AddForce(Vector3.up * upward, ForceMode.Impulse);

}

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject == FinalPillar && transform.position.y > collider.gameObject.transform.position.y + 16.5)
        {
            if (countdown.start)
            {
                Destroy(FinalGem);
                StartCoroutine(FadeInLosePanel());
                countdown.start = false;
            }
            
        }

        if (collider.gameObject != currentPillar && transform.position.y > collider.gameObject.transform.position.y + 16.5 && collider.gameObject != startingPillar)
        {
            currentPillar = collider.gameObject;

            isJumping = false;
        }
        if (collider.gameObject == currentPillar || collider.gameObject == startingPillar)
        {
            isJumping = false;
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

        int rounded = Mathf.CeilToInt(timer.timeRemaining);
        UserData.UpdateGems(player.coinCount+UserData.gems);

        timeText.text = $":{90-rounded}";
        gemsText.text = $"{player.coinCount}";
        endCanvasHeader.text = "You Lose!";
        endGameCanvas.SetActive(true);

        
    }
    Vector3 FindBestNextPillarPos()
    {
        int pillNum = 0;
        if (currentPillar == allPillars[9])
        {
            pillNum = 1;
        }
        else if (currentPillar == allPillars[8])
        {
            pillNum = UnityEngine.Random.Range(1, 2);
        }
        else
        {
            pillNum = UnityEngine.Random.Range(1, 3);
        }

        Vector3 tempCoordinates = allPillars[Array.IndexOf(allPillars, currentPillar) + pillNum].transform.position;
        float randX = UnityEngine.Random.Range(-1.4f, 1.4f);
        float randZ = UnityEngine.Random.Range(-.8f, .8f);
        Vector3 targetCoordinates = new Vector3(tempCoordinates.x + randX, tempCoordinates.y + 16.8804f, tempCoordinates.z+ randZ);
        return (
            targetCoordinates
        );

    }
    public (Vector3 forwardForce, float upwardForce) CalculateJumpForces(Vector3 startPos, Vector3 targetPos, float gravity, float timeToTarget)
    {
        Vector3 displacement = targetPos - startPos;

        Vector3 horizontalDisplacement = new Vector3(displacement.x, 0, displacement.z);
        float horizontalDistance = horizontalDisplacement.magnitude;

        float verticalDistance = displacement.y;

        float initialUpwardVelocity = (verticalDistance + 0.5f * gravity * Mathf.Pow(timeToTarget, 2)) / timeToTarget;

        Vector3 horizontalVelocity = horizontalDisplacement.normalized * (horizontalDistance / timeToTarget);

        Vector3 forwardForce = horizontalVelocity * aiBody.mass; // F = m * a
        float upwardForce = initialUpwardVelocity * aiBody.mass;

        return (forwardForce, upwardForce);
    }





}
