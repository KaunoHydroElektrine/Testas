using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    Vector2 movementVector;
    Vector2 spawnPoint = Vector2.one;
    Rigidbody2D rb;
    int maxHealth = 3;
    int health;
    public int Health
    {
        get
        {
            return health;
        }
        set 
        { 
            health = value;
        }
    }

    private void Awake()
    {
        spawnPoint.x = spawnPoint.x * Random.Range(-8f, 8f);
        spawnPoint.y = spawnPoint.y * Random.Range(-4.5f, 4.5f);
        this.transform.position = spawnPoint;
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        movementVector.x = Random.Range(-1, 1);
        movementVector.y = Random.Range(-1, 1);
        rb.AddRelativeForce(movementVector * 150);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Bullet"))
        {
            health -= 1;
        }    
    }

    private void Update()
    {
        if (health == 0)
        {
            Destroy(this.gameObject);
        }
    }


}
