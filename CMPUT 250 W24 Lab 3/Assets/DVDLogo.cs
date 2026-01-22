using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DVDLogo : MonoBehaviour
{
    //Speed it moves at
    public float speed = 3;

    //Bounds of the screen (could get these with camera bounds but we can do this since it's a fixed camera)
    public float X_Max = 5, Y_Max = 4;

    //Base spin speed (degrees per second)
    public float spinSpeed = 0.1f;

    //How much randomness bounces can add/subtract (keep this small for gentle nudges)
    public float spinBounceRandom = 2f;

    //How strongly a bounce nudges toward the new target (0 = almost none, 1 = instant)
    [Range(0f, 1f)]
    public float spinNudgeStrength = 0.15f;

    //Clamp so it stays barely rotating
    public float minSpinSpeed = 1f;
    public float maxSpinSpeed = 10f;

    //Current direction
    private Vector3 direction;

    private float currentSpinSpeed;

    // Start is called before the first frame update
    void Start()
    {
        //Randomly initialize direction
        direction = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
        direction.Normalize();

        currentSpinSpeed = spinSpeed;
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

    private void BounceAffectsSpin()
    {
        //Reverse spin direction on bounce
        float newSign = (currentSpinSpeed >= 0f) ? -1f : 1f;

        //Pick a gentle target magnitude near the base speed (no accumulation)
        float targetMag = spinSpeed + Random.Range(-spinBounceRandom, spinBounceRandom);
        targetMag = Mathf.Clamp(Mathf.Abs(targetMag), minSpinSpeed, maxSpinSpeed);

        //Nudge the current magnitude slightly toward the target
        float currentMag = Mathf.Abs(currentSpinSpeed);
        float newMag = Mathf.Lerp(currentMag, targetMag, spinNudgeStrength);

        currentSpinSpeed = newSign * newMag;
    }

    // Update is called once per frame
    void Update()
    {
        //Move in direction unless we'd go out of bounds, if so bounce with some randomness

        Vector3 newPosition = transform.position + direction * Time.deltaTime * speed;
        bool bounced = false;

        //See if a bounce needs to happen before moving
        if (newPosition.x > X_Max)
        {
            FlipDirectionX();
            bounced = true;

        }
        else if (newPosition.x < -1 * X_Max)
        {
            FlipDirectionX();
            bounced = true;
        }

        if (newPosition.y > Y_Max)
        {
            FlipDirectionY();
            bounced = true;
        }
        else if (newPosition.y < -1 * Y_Max)
        {
            FlipDirectionY();
            bounced = true;
        }

        if (bounced)
        {
            BounceAffectsSpin();
        }

        transform.Rotate(0f, 0f, currentSpinSpeed * Time.deltaTime);

        transform.position += direction * Time.deltaTime * speed;
    }
}
