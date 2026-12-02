using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    public TimerManager timerHud;
    public GameObject skier;
    private PlayerControls playerControls;
    public GameObject youDidItPanel;

    //Audio Variables
    public AudioClip cheer;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        audioSource = GetComponent<AudioSource>();
        youDidItPanel.SetActive(false);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {
            // Stop player movement on collision
            playerControls.inputEnabled = false;

            // Call StopTimer() function from timerScript
            timerHud.StopTimer();

            // Display YouDidItPanel
            youDidItPanel.SetActive(true);

            // Sound effect of cheer is played if not playing already
            if (audioSource.isPlaying == false)
            {
                audioSource.PlayOneShot(cheer);
            }

            // Invoke a method with a delay
            Invoke("LoadNextScene", 5f); // Change 5f to your desired delay
        }
    }

    void LoadNextScene()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}