using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class player : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    Rigidbody2D playerRB;
    [SerializeField] inputsystem inputSystemPlayer;

    public int playerHealth = 10;
    public int playerMaxHealth = 15;

    public int currentScore = 0;

 public dodgerAtrributes playerAttributes;
private SpriteRenderer sr;

    void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
        playerRB = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        playerAttributes = new dodgerAtrributes(10, 15, 0);
    }

    IEnumerator FlashRed()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
    }

    // Update is called once per frame
    void Update()
    {
        int moveDirection = 0;
        
        Vector2 screenPos;

       
        if (inputSystemPlayer.playerInputIsPressing(out screenPos))
        {
            Vector3 touchPos = Camera.main.ScreenToWorldPoint
            (new Vector3(screenPos.x, screenPos.y, 0f));

            if (touchPos.x < 0)
            {
                moveDirection = -1;
            }
            else
            {
                moveDirection = 1;
            }
    
        }

        Vector3 viewportPos = Camera.main.WorldToViewportPoint(playerRB.position);
            if ((viewportPos.x < 0f && moveDirection < 0) || (viewportPos.x > 1f && moveDirection > 0))
            {
                moveDirection = 0;
            }
            playerRB.linearVelocityX = moveDirection * moveSpeed;

            
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            StartCoroutine(FlashRed());
            Debug.Log("Ouch, Player hit an obstacle!");
                playerHealth -= 1;
            Debug.Log("health: " + playerAttributes.getplayerHealth()); 
            if (playerHealth <= 0)
                StartCoroutine(ResetSceneAfterDelay(0.5f));
        }
    }
    IEnumerator ResetSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(0);
    }

        private void OnDeath()
    {
        if (playerHealth <= 0)
        {
            TMPro.TextMeshProUGUI gameOverText = GameObject.Find("GameOverText").GetComponent<TMPro.TextMeshProUGUI>();
        }
    }
}
