using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DVDLogo : MonoBehaviour
{
    // Size scale speed
    public float scaleChangeSpeed = 2f; 

    // Target Size
    private Vector3 targetScale;

    //Speed it moves at
    public float speed = 3;

    //Bounds of the screen (could get these with camera bounds but we can do this since it's a fixed camera)
    public float X_Max = 5, Y_Max = 4;

    //Current direction
    private Vector3 direction;

    // Start is called before the first frame update
    void Start()
    {
        //Randomly initialize direction
        direction = new Vector3(Random.Range(-1f,1f), Random.Range(-1f,1f));
        direction.Normalize();

    }

    private void FlipDirectionX(){
        direction.x*=-1;
        direction.x+= Random.Range(-0.1f,0.1f);
        direction.y+= Random.Range(-0.1f,0.1f);
        direction.Normalize();
    }

    private void FlipDirectionY(){
        direction.y*=-1;
        direction.x+= Random.Range(-0.1f,0.1f);
        direction.y+= Random.Range(-0.1f,0.1f);
        direction.Normalize();
    }

    private void PickNewTargetScale(int dir)
    {
        float newSize = Random.Range(1f, 3f);
        targetScale = new Vector3(dir*newSize, dir*newSize, transform.localScale.z);
    }


    // Update is called once per frame
    void Update()
        {
            transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * scaleChangeSpeed
        );

        //Move in direction unless we'd go out of bounds, if so bounce with some randomness

        Vector3 newPosition = transform.position + direction*Time.deltaTime*speed;  

        //See if a bounce needs to happen before moving
        if (newPosition.x>X_Max){
            FlipDirectionX();
            PickNewTargetScale(1);
            
        }
        else if (newPosition.x<-1*X_Max){
            FlipDirectionX();
            PickNewTargetScale(-1);
        }

        if (newPosition.y>Y_Max){
            FlipDirectionY();
            PickNewTargetScale(1);
        }
        else if (newPosition.y<-1*Y_Max){
            FlipDirectionY();
            PickNewTargetScale(-1);
        }

        transform.position += direction*Time.deltaTime*speed;
    }
}
