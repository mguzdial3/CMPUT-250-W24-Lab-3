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

    //Scale controller for x and y
    private float SCALE_MIN = 0.2f, SCALE_MAX = 1f;
    private float SCALE_STEP = 0.005f;

    // Start is called before the first frame update
    void Start()
    {
        //Randomly initialize direction
        direction = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
        direction.Normalize();

        // Make scale at max
        transform.localScale = new Vector3(SCALE_MAX, SCALE_MAX);
    }

    private void FlipDirectionX()
    {
        direction.x *= -1;
        direction.x += Random.Range(-0.1f, 0.1f);
        direction.y += Random.Range(-0.1f, 0.1f);
        direction.Normalize();
    }

    private void FlipDirectionY()
    {
        direction.y *= -1;
        direction.x += Random.Range(-0.1f, 0.1f);
        direction.y += Random.Range(-0.1f, 0.1f);
        direction.Normalize();
    }

    // Update is called once per frame
    void Update()
    {
        //Move in direction unless we'd go out of bounds, if so bounce with some randomness

        Vector3 newPosition = transform.position + direction * Time.deltaTime * speed;

        //See if a bounce needs to happen before moving
        if (newPosition.x > X_Max)
        {
            FlipDirectionX();

        }
        else if (newPosition.x < -1 * X_Max)
        {
            FlipDirectionX();
        }

        if (newPosition.y > Y_Max)
        {
            FlipDirectionY();
        }
        else if (newPosition.y < -1 * Y_Max)
        {
            FlipDirectionY();
        }

        transform.position += direction * Time.deltaTime * speed;

        Vector3 currentScale = transform.localScale;
        // Flip scale direction if at min or max
        if (currentScale.x >= SCALE_MAX || currentScale.y >= SCALE_MAX || currentScale.x <= SCALE_MIN || currentScale.y <= SCALE_MIN)
        {
            SCALE_STEP *= -1;
        }

        currentScale += new Vector3(SCALE_STEP, SCALE_STEP);
        transform.localScale = currentScale;
    }
}
