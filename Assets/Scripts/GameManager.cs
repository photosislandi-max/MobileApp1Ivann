using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] baseBrick[] enemyTypes;
    public GameObject enemyPrefab;

    inputsystem inputSystem;

    public dodgerAtrributes playerAttributes;

    [SerializeField] float spawnRate;

    bool gamestarted = false;

    public int score;

    Vector2 screenPos;
    [SerializeField]player player;
    private AudioSource audioSource;
 void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void spawnEnemy()
    {
        float randomX = Random.Range(0f, 1f);

        int randomEnemy = Random.Range(0, 2);

        Vector2 viewPortPos = new Vector2(randomX, 1.5f);

        Vector2 worldPos = Camera.main.ViewportToWorldPoint(viewPortPos);

        Instantiate(enemyTypes[randomEnemy], worldPos, Quaternion.identity);
        if (randomEnemy == 0)
        {
           Debug.Log("Spawned fast brick");
        }
        else if (randomEnemy == 1)
        {
            Debug.Log("Spawned slow brick");
        }

        score = player.playerAttributes.getScore()+1;
        player.playerAttributes.settingScore(score);
        audioSource.Play();
        Debug.Log("Score: " + score);
    }

    void startSpawningEnemy()
    {
        InvokeRepeating("spawnEnemy", 1f, spawnRate);
    }

    private void Update()
    {
        if (transform.GetComponent<inputsystem>().playerInputIsPressing(out screenPos) && !gamestarted)
        {
            startSpawningEnemy();
            gamestarted = true;
        }

    }



}
    
