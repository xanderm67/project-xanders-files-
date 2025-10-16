using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Rigidbody2D enemyRb;

    public float speed = 5f;

    public float changeTime = 3;

    float timer;

    int direction = 1;

    void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        
        timer = changeTime;
    }

    void Update()
    {
        // Start counting down the timer
        timer -= Time.deltaTime;

        // check when the timer reaches 0
        if(timer < 0)
        {
	       // Inverse the current direction
	       direction = -direction;
		 
       // Set timer back to start
	       timer = changeTime;
   }
    }

    void FixedUpdate()
    {
        // Store the Rigidbody2D's position
        Vector2 position = enemyRb.position;
	   
	  // Get the x position and move it in the current direction
       position.x = position.x + speed * Time.deltaTime * direction;

       // Set current position to the new updated position
       enemyRb.MovePosition(position);
    }

}
