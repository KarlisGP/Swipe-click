using UnityEngine;

public class Target : MonoBehaviour
{
    private Rigidbody targetRb;
    private GameManager gameManager;

    private float minSpeed = 12;
    private float maxSpeed = 16;
    private float maxTorque = 10;
    private float xRange = 4;
    private float ySpawnPos = -6;

    public ParticleSystem explosionParticle;
    public int pointValue;

    void Start()
    {
        targetRb = GetComponent<Rigidbody>();
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();

        targetRb.AddForce(RandomForce(), ForceMode.Impulse);
        targetRb.AddTorque(RandomTorque(), RandomTorque(), RandomTorque(), ForceMode.Impulse);
        transform.position = RandomSpawnPos();
    }

    // Called by ClickAndSwipe script
    public void DestroyTarget()
    {
        if (gameManager.isGameActive)
        {
            Destroy(gameObject);
            Instantiate(explosionParticle, transform.position, explosionParticle.transform.rotation);
            
            if (gameObject.CompareTag("Bad"))
            {
                gameManager.GameOver();
            }
            else
            {
                gameManager.UpdateScore(pointValue);
            }
        }
    }

    // FIX: Only lose a life if hitting the SENSOR
    private void OnTriggerEnter(Collider other)
    {
        // Check if the fruit fell into the Sensor at the bottom
        if (other.CompareTag("Sensor"))
        {
            Destroy(gameObject);

            // If it's a good fruit and the game is active, lose a life
            if (!gameObject.CompareTag("Bad") && gameManager.isGameActive)
            {
                gameManager.UpdateLives(-1);
            }
        }
    }

    Vector3 RandomForce() { return Vector3.up * Random.Range(minSpeed, maxSpeed); }
    float RandomTorque() { return Random.Range(-maxTorque, maxTorque); }
    Vector3 RandomSpawnPos() { return new Vector3(Random.Range(-xRange, xRange), ySpawnPos); }
}