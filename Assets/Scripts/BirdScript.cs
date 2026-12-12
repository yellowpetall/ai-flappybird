using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public LogicScript logic;
    public bool isBirdAlive = true;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<LogicScript>(); 
    }

    void Update()
    {
        bool checkedAlive =  CheckIfBirdAlive();
        if (Input.GetKeyDown(KeyCode.Space) && checkedAlive)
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
            logic.GameOver();
            return false;
        }
        return true;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.GameOver();
        isBirdAlive = false;
    }

}