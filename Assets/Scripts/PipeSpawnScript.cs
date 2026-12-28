using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 3;
    private float timer = 0; // We can make this one private because we won't be changing it in the editor.
    
    public float heightOffset = 10;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipes();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Make the pipe prefab appear every 2 seconds
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            spawnPipes();
            timer = 0; 
        }
    }

    void spawnPipes()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation, transform);
    }

    public void ResetSpawner()
    {
        foreach (Transform child in transform)
        {
            // Destroy only takes effect at the end of the frame, so disable the pipe right away
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
        timer = 0;
        spawnPipes();
    }
}
