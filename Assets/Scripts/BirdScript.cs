using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public LogicScript logic;
    public bool isBirdAlive = true;
    private Vector3 startPosition;

    void Awake()
    {
        startPosition = transform.position;
    }

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<LogicScript>(); 
    }

    void Update()
    {
        bool checkedAlive =  CheckIfBirdAlive();
        if (Input.GetKeyDown(KeyCode.Space) && checkedAlive && transform.position.y<16)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }
    }

    private bool CheckIfBirdAlive()
    {
        if (!isBirdAlive)
        {
            return false;
        }
        else if (transform.position.y < -17 )
        {
            isBirdAlive=false;
            logic.GameOver();
            return false;
        }
        return true;
    }

    public void ResetBird()
    {
        transform.SetPositionAndRotation(startPosition, Quaternion.identity);
        myRigidbody.linearVelocity = Vector2.zero;
        myRigidbody.angularVelocity = 0f;
        isBirdAlive = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Count each death only once
        if (!isBirdAlive) return;

        logic.GameOver();
        isBirdAlive = false;
    }

}