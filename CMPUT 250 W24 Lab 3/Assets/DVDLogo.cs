using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DVDLogo : MonoBehaviour
{
    //Speed it moves at
    public float speed = 3;

    //Bounds of the screen (could get these with camera bounds but we can do this since it's a fixed camera)
    public float X_Max = 5, Y_Max = 4;

    //Current direction
    private Vector3 direction;

    private int edgeCollisions = 0;
    public Sprite newSprite;
    private SpriteRenderer spriteRenderer;
    private bool finished = false;

    // Start is called before the first frame update
    void Start()
    {
        //Randomly initialize direction
        direction = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
        direction.Normalize();
        spriteRenderer = GetComponent<SpriteRenderer>();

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

    // Update is called once per frame
    void Update()
    {
        if (finished)return;
        //Move in direction unless we'd go out of bounds, if so bounce with some randomness
        Vector3 newPosition = transform.position + direction * Time.deltaTime * speed;

        if (edgeCollisions < 5)
        {
            //See if a bounce needs to happen before moving
            if (newPosition.x > X_Max)
            {
                FlipDirectionX();
                edgeCollisions ++;

            }
            else if (newPosition.x < -1 * X_Max)
            {
                FlipDirectionX();
                edgeCollisions ++;
            }

            if (newPosition.y > Y_Max)
            {
                FlipDirectionY();
                edgeCollisions ++;
            }
            else if (newPosition.y < -1 * Y_Max)
            {
                FlipDirectionY();
                edgeCollisions ++;
            }

            transform.position += direction * Time.deltaTime * speed;
        }
        else
        {
            if (newSprite != null)
            {
                spriteRenderer.sprite = newSprite;
                speed = 0f;     // or: finished = true;  (to stop Update logic)
                finished = true;
            }   
        }
      
    }
}
