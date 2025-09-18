using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DVDLogo : MonoBehaviour
{
    //Speed it moves at
    public float speed = 3;

    //Bounds of the screen (could get these with camera bounds but we can do this since it's a fixed camera)
    public float X_Max = 5,
        Y_Max = 4;

    public float RescaleFactor = 1.1f;

    //Current direction
    private Vector3 direction;

    private int bounce_count = 0;
    public Text TextComponent;

    // Start is called before the first frame update
    void Start()
    {
        //Randomly initialize direction
        direction = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
        direction.Normalize();

        UpdateTextComponent();
    }

    private void FlipDirectionX()
    {
        direction.x *= -1;
        direction.x += Random.Range(-0.1f, 0.1f);
        direction.y += Random.Range(-0.1f, 0.1f);
        direction.Normalize();
        gameObject.transform.localScale *= RescaleFactor;
        Bounce();
    }

    private void FlipDirectionY()
    {
        direction.y *= -1;
        direction.x += Random.Range(-0.1f, 0.1f);
        direction.y += Random.Range(-0.1f, 0.1f);
        direction.Normalize();
        gameObject.transform.localScale *= (1.0f / RescaleFactor);
        Bounce();
    }

    private void Bounce()
    {
        bounce_count += 1;
        UpdateTextComponent();
    }

    private void UpdateTextComponent()
    {
        TextComponent.text = bounce_count.ToString();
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
    }
}
