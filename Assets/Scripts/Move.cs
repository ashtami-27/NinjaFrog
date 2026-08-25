using UnityEngine;

public class Move : MonoBehaviour
{
    public Transform[] points;
    public float speed = 2f;

    private int currentPoint = 1;

    void Start()
    {
        transform.position = points[0].position;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            points[currentPoint].position,
            speed * Time.deltaTime
        );

        // Destination pe pahunch gaya
        if (transform.position == points[currentPoint].position)
        {
            if (currentPoint == 1)
                currentPoint = 0;
            else
                currentPoint = 1;
        }
    }
}