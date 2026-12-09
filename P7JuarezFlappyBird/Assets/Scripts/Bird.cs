using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bird : MonoBehaviour
{
    //Create the variable for the bird
    private Rigidbody2D rb2d;
    public float upForce = 200f;
    private bool isDead = false;
    private Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }
    
    // Update is called once per frame
    void Update()
    {
        //Check if the bird is dead, if so, return and do not allow any further movement
        if (isDead == false)
        {






            //Check if the player presses the space bar or clicks the mouse button for movement 
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                //Reset the velocity of the bird to zero 
                rb2d.velocity = Vector2.zero;

                //Add an upward force to the bird
                rb2d.AddForce(new Vector2(0, upForce));
                //Play the flap animation 
                anim.SetTrigger("flap");
            }
        }
    
    }

    void OnCollisionEnter2D()
    {
        //Set the bird to dead 
        isDead = true;
        //Play the die animation
        anim.SetTrigger("die");




    }
}
