using UnityEngine;

public class EnemyGroupMovement : MonoBehaviour
{
    public float speed = 2f;
    public float leftLimit = -6f;
    public float rightLimit = 6f;

    private int direction = 1;

    void Update()
    {
        transform.Translate(Vector3.right * speed * direction * Time.deltaTime);

        if (transform.position.x >= rightLimit)
            direction = -1;
        else if (transform.position.x <= leftLimit)
            direction = 1;
    }
}
