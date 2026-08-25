using UnityEngine;

public class Particle : MonoBehaviour
{
    public float speed = 3f;
    private bool goLeft = true;

    void Update()
    {
        if (goLeft)
        {
            transform.position += Vector3.left * speed * Time.deltaTime;

            if (transform.position.x <= 22.3f)
            {
                goLeft = false;
            }
        }
        else
        {
            transform.position += Vector3.right * speed * Time.deltaTime;

            if (transform.position.x >= 25.5f)
            {
                goLeft = true;
            }
        }
    }
}