using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public CountScore scoreCounter;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }
    }

    // Boruların ortasındaki görünmez (Is Trigger işaretli) alandan geçerken çalışır
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("Pipe"))
        {
            scoreCounter.AddScore();
        }
    }

    // Borunun kendisine (katı yüzeye) fiziksel olarak çarptığında çalışır
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Pipe"))
        {
            Debug.Log("Boruya çarptı!");
            // Buraya oyun bitiş (Game Over) kodunu ekleyebilirsin
        }
    }
}