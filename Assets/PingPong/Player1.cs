using UnityEngine;

public class Player1 : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 12f;

    private float moveDirection = 0f;

    void Update()
    {
        moveDirection = 0f;

        if (Input.GetKey(KeyCode.W))
        {
            moveDirection = 1f; 
        }
        else if (Input.GetKey(KeyCode.S))
        {
            moveDirection = -1f; 
        }
        rb.linearVelocityY = moveDirection * moveSpeed;
    }
}