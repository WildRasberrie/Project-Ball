using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    float moveX,moveY;
    public float speed;
    Rigidbody rb;
    public Transform respawn;
    public Vector3 offset = new Vector3 (0,2,0);
    float accel = 3f;
    float maxSpeed = 30f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //grabbing Rigidbody
        rb= GetComponent<Rigidbody>();
        //setting up speed
        speed = 7f;
        respawn = GameObject.FindGameObjectWithTag("Respawn").transform;
    }

//movement code pulled from Unity Learn : Using Input System
    private void OnMove(InputValue movementValue) {
        Vector2 movement = movementValue.Get<Vector2>();
        
        moveX = movement.x;
        moveY = movement.y;

    }

    void FixedUpdate(){
        Vector3 move = new Vector3 (moveX, 0.0f, moveY);

        rb.AddForce(move * speed);

        //if player falls below track, player will go to respawn point
        if (transform.position.y < -10f || transform.position.y > 100){
            transform.position = new Vector3 (respawn.position.x,respawn.position.y + offset.y,respawn.position.z); // reset position to spwn point
        }
        if (rb.linearVelocity.magnitude > maxSpeed){
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed; // cap max speed
        }

    }

    //if player hits barrier, player will gain speed boost;
    //Grabbed col code form Unity DOC  Collision.gameObject
    void OnCollisionEnter(Collision col){
        if(col.gameObject.tag =="Barrier"){
            rb.AddForce(rb.linearVelocity * accel, ForceMode.VelocityChange);
            print ("Boost!!!!");
        }

        if(col.gameObject.tag == "Ramp"){
            rb.AddForce(rb.linearVelocity.normalized *maxSpeed, ForceMode.VelocityChange);
        }

        if(col.gameObject.tag =="Stopper"){
            rb.linearVelocity = Vector3.zero;
            print ("Stop!!!!");
        }

        if(col.gameObject.tag == "Finish"){
            transform.position = respawn.position + offset; //reset position to spawn point
            print("You Win!");
        }
    }



}
