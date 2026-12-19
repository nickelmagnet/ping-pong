using UnityEngine;

public class Player2 : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 12f;

    private float moveDirection = 0f;

    void Update()
    {
        moveDirection = 0f;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            moveDirection = 1f;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            moveDirection = -1f;
        }
        rb.linearVelocityY = moveDirection * moveSpeed;
    }
}