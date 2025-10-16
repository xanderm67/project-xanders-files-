using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float moveSpeed = 5f;
    private Vector2 movementInput;


    // Start is called before the first frame update
    void Start()
    {
     rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // Get horizontal and vertical input from the keyboard 
        float moveX = Input.GetAxis("Horizontal");
               // Store the input in at Vector2
       movementInput = new Vector2(moveX, 0).normalized;
    }



       void FixedUpdate()
       {

        // Set the Rigidbody2D's velocity directly
        rb.velocity = movementInput * moveSpeed;

       }
}
    