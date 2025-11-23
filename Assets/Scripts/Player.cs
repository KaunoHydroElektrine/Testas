using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public GameObject bullet;
    public float movementSpeed = 50;
    public float rotationSpeed = 250;
    Vector2 movementVector = Vector2.up;
    Vector3 rotation;
    InputAction movementInput;
    InputAction shootingInput;
    Rigidbody2D rb;

    private void Awake()
    {
        movementInput = InputSystem.actions.FindAction("Move");
        shootingInput = InputSystem.actions.FindAction("Attack");
        
        rb = GetComponent<Rigidbody2D>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            Destroy(this.gameObject);
        }
    }
    private void Update()
    {
        if( shootingInput.ReadValue<bool>() == true) // make shoot
        {
            Instantiate(bullet);
        }
        rb.AddRelativeForce(movementVector * movementInput.ReadValue<Vector2>() * Time.deltaTime * movementSpeed);
        
        rotation.z = -movementInput.ReadValue<Vector2>().x;
        rb.transform.Rotate(rotation * Time.deltaTime * rotationSpeed);
    }

}
