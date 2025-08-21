using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseCanvas;
    private bool isPaused = false;
    private StartCountdown countdown;
    private Rigidbody[] allBodies;
    private Vector3[] savedVelocities;
    private Vector3[] savedAngularVelocities;

    void Awake()
    {
        allBodies = FindObjectsOfType<Rigidbody>();
        savedVelocities = new Vector3[allBodies.Length];
        savedAngularVelocities = new Vector3[allBodies.Length];
    }

void Start()
    {
        countdown = FindObjectOfType<StartCountdown>();
    }

    public void TogglePause()
    {
        
            if (!isPaused)
            {

                for (int i = 0; i < allBodies.Length; i++)
                {
                    savedVelocities[i] = allBodies[i].velocity;
                    savedAngularVelocities[i] = allBodies[i].angularVelocity;
                    allBodies[i].isKinematic = true; 
                }
                countdown.start = false;
                pauseCanvas.SetActive(true);
                Time.timeScale = 0;
                isPaused = true;
            }
            else
            {
                Debug.Log("Resuming game...");
                Time.timeScale = 1;
                for (int i = 0; i < allBodies.Length; i++)
                {
                    allBodies[i].isKinematic = false;
                    allBodies[i].velocity = savedVelocities[i];
                    allBodies[i].angularVelocity = savedAngularVelocities[i];
                }
                countdown.start = true;
                pauseCanvas.SetActive(false);
                isPaused = false;
            
        }
        

    }

    public void ResumeGame() => TogglePause();

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoHome()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Home");
    }
}
