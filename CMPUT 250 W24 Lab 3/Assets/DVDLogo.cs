using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DVDLogo : MonoBehaviour
{
    //Speed it moves at
    public float speed = 5;

    // Fireball
    private SpriteRenderer fireball;

    //Bounds of the screen 
    public float X_Max = 8f, Y_Max = 4.5f;

    //Current direction
    private Vector3 direction;

    // Start is called before the first frame update
    void Start()
    {

        fireball = GetComponent<SpriteRenderer>();

        // fixed bounds
        X_Max = 8f;
        Y_Max = 4.5f;

        Debug.Log("X_Max: " + X_Max + ", Y_Max: " + Y_Max);

        direction = new Vector3(
            Random.value < 0.5f ? -1f : 1f,
            Random.value < 0.5f ? -1f : 1f,
            0
        ).normalized;
    }

    private void FlipDirectionX()
    {
        fireball.flipX = !fireball.flipX;
        direction.x += Random.Range(-0.1f, 0.1f);
        direction.y += Random.Range(-0.1f, 0.1f);
        direction.Normalize();
        direction.x = Mathf.Abs(direction.x) * (fireball.flipX ? -1 : 1);
    }

    private void FlipDirectionY()
    {
        direction.x += Random.Range(-0.1f, 0.1f);
        direction.y += Random.Range(-0.1f, 0.1f);
        direction.Normalize();
        direction.y *= -1;
        if (transform.position.y > 0) direction.y = -Mathf.Abs(direction.y);
        else direction.y = Mathf.Abs(direction.y);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 newPosition = transform.position + direction * Time.deltaTime * speed;

        // Check X bounds
        if (newPosition.x > X_Max || newPosition.x < -X_Max)
        {
            FlipDirectionX();
            newPosition.x = Mathf.Clamp(newPosition.x, -X_Max, X_Max);
        }

        // Check Y bounds
        if (newPosition.y > Y_Max || newPosition.y < -Y_Max)
        {
            FlipDirectionY();
            newPosition.y = Mathf.Clamp(newPosition.y, -Y_Max, Y_Max);
        }

        transform.position = newPosition;
    }
}