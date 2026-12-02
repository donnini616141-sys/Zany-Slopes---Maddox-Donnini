
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class YetiCollider : MonoBehaviour
{
    // Variables and Classes
    public Animator animator;
    public float speed = 8f;
    //Where the yeti stops moving at
    public float stopPosition;

    public GameObject skier;
    public Transform skierCamera;
    private PlayerControls playerControls;

    public AudioClip roar;
    private AudioSource audioSource;

    public float aggressiveDistance = 6f;
    private Vector2 direction;

    // Behaviors
    public bool followPlayer = false;
    public bool moveDownRight = false;
    public bool speedUp = false;
    public GameObject gameOverPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        audioSource = GetComponent<AudioSource>();
        gameOverPanel.SetActive(false);
    }


    // Update is called once per frame
    void Update()
    {
        float tempSpeed = 0f;
        
        if (skier.transform.position.y < this.transform.position.y + aggressiveDistance && playerControls.hasStarted == true)
        {
            // Yeti movement triggered
            if (followPlayer)
            {
                direction = skier.transform.position - this.transform.position;
            }
            else if (moveDownRight)
            {
                direction = new Vector2(1, -1);
            }
            else
            {
                direction = new Vector2(1, 0);
            }
            
            if (speedUp && speed != 0)
            {
                float skierX = skier.transform.position.x;
                float skierY = skier.transform.position.y;
                float yetiX = this.transform.position.x;
                float yetiY = this.transform.position.y;
                tempSpeed = Mathf.Log(Mathf.Sqrt(Mathf.Pow(skierX - yetiX, 2) + Mathf.Pow(skierY - yetiY, 2)));
            }

            // Normalize direction for consistent speed
            direction.Normalize();

            // Move yeti using new direction
            transform.Translate(direction * (speed + tempSpeed) * Time.deltaTime);

            // Animate walking yeti
            animator.SetFloat("Speed", (speed + tempSpeed));
        }
        
        if (skier.transform.position.y < stopPosition)
        {
            speed = 0;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {
            // Detach camera from skier
            skierCamera.parent = null;

            // Rotate skier 90 degrees
            skier.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            // Reposition skier above the yeti
            skier.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + 1);

            // Stop skier movement on collision
            playerControls.inputEnabled = false;

            // Sound effect of roar is played if not playing already
            if (audioSource.isPlaying == false)
            {
                audioSource.PlayOneShot(roar);
            }

            gameOverPanel.SetActive(true);
            speed = 0;

            // Invoke a method with a delay
            Invoke("RestartScene", 3f);
        }
    }

    void RestartScene()
    {
        // Restart the game based on current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}