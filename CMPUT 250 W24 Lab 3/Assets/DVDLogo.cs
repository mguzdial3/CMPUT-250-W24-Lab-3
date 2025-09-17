using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DVDLogo : MonoBehaviour
{
    //Speed it moves at
    public float speed = 3;
    public GameObject circle;

    //Bounds of the screen (could get these with camera bounds but we can do this since it's a fixed camera)
    public float X_Max = 5, Y_Max = 4;

    //Current direction
    private Vector3 direction;

    // Start is called before the first frame update
    void Start()
    {
        //Randomly initialize direction
        direction = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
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

    // Update is called once per frame
    void Update()
    {
        //Move in direction unless we'd go out of bounds, if so bounce with some randomness

        SpriteRenderer circleSprite = circle.GetComponent<SpriteRenderer>();
        Color randomColor = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
        Vector3 newPosition = transform.position + direction*Time.deltaTime*speed;
        Debug.Log(randomColor);
        //See if a bounce needs to happen before moving
        if (newPosition.x > X_Max)
        {
            FlipDirectionX();
            circleSprite.color = randomColor;
        }
        else if (newPosition.x < -1 * X_Max)
        {
            FlipDirectionX();
            circleSprite.color = randomColor;
        }

        if (newPosition.y > Y_Max)
        {
            FlipDirectionY();
            circleSprite.color = randomColor;
        }
        else if (newPosition.y < -1 * Y_Max)
        {
            FlipDirectionY();
            circleSprite.color = randomColor;
        }

        transform.position += direction*Time.deltaTime*speed;
    }
}
