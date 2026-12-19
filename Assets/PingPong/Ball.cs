using UnityEngine;
using TMPro;
using System;

public class Ball : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 10f;
    public float speedIncRate = 0.1f;
    public int playerscore_1 = 0;
    public int playerscore_2 = 0;
    public TMP_Text scoreText_1;
    public TMP_Text scoreText_2;
    public bool isGameOver = false;

    void Start()
    {
        Vector2 direction = new Vector2(0.7f,0.7f);
        rb.linearVelocity = direction.normalized * moveSpeed;
    }
    void Update()
    {
        Vector3 dir = rb.linearVelocity.normalized;
        moveSpeed += speedIncRate * Time.deltaTime;
        rb.linearVelocity = dir * moveSpeed;
        Debug.Log($"X = {rb.linearVelocityX}, Y = {rb.linearVelocityY}, Mag = {rb.linearVelocity.magnitude}");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wall3"))
        {
            playerscore_2 = playerscore_2 + 1;
            scoreText_2.text = playerscore_2.ToString();
            ResetBall();
        }
        else if (collision.CompareTag("Wall4"))
        {
            playerscore_1 = playerscore_1 + 1;
            scoreText_1.text = playerscore_1.ToString();
            ResetBall();
        }   
    }
    public void ResetBall()
    {
        moveSpeed = 10f;
        transform.position = Vector2.zero;
        Vector2 direction = new Vector2(0.7f, 0.7f);
        rb.linearVelocity = direction.normalized * moveSpeed;
    }
}
