using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField] Transform PlayerLoc;
    [SerializeField] Vector3 offset;
    Vector3 velocity = Vector3.zero;
    float heightOffset,ZOffset;
    float originHeight,originZ;
    public float camSpeed = 0.5f;

    void Start(){
        originHeight = transform.position.y;
        originZ = transform.position.z;
    }

    void Update()
    {
        // from Unity DOC 
         // Smoothly move the camera towards that target position. The velocity 
        // decreases as the camera moves closer to the target position

        this.transform.position = Vector3.SmoothDamp(transform.position, 
        new Vector3(PlayerLoc.position.x + offset.x, heightOffset, ZOffset),
        ref velocity, camSpeed); // last value is the amount of time to reach target

        //keep camera from going below player on arches 
        //if (transform.position.y < 20f){
            //PlayerLoc.eulerAngles = new Vector3(0,0,0);
            //this.transform.eulerAngles = new Vector3(0,0,0);
        //}


        if (transform.position.y > PlayerLoc.position.y){
            heightOffset = originHeight;
        }else{
            heightOffset = PlayerLoc.position.y + offset.y;
        }

        if (transform.position.z > PlayerLoc.position.z+offset.z){
            ZOffset = originZ;
        } else {
            ZOffset = PlayerLoc.position.z + offset.z;
        }
            
        if (transform.position.y > 20f){
            PlayerLoc.eulerAngles = new Vector3(0,180,0);
            //this.transform.eulerAngles = new Vector3(0,180,0);

        }
        
    }
}
