using UnityEngine;

public class Ball : MonoBehaviour
{
    public Rigidbody2D rb;
    public float startingSpeed;

    int[] arr2 = new int[] { 45, -45, 135, -135 };
    Vector2 startingPosition;

    void Start()
    {
        startingPosition = rb.position; // 처음 위치 기억!
        LaunchBall(); // 출발!
    }

    void LaunchBall()
    {
        int yVelocityrandomIndex = UnityEngine.Random.Range(0, arr2.Length);
        int angle = arr2[yVelocityrandomIndex];
        float radian = angle * Mathf.Deg2Rad;
        float xVelocity = Mathf.Cos(radian);
        float yVelocity = Mathf.Sin(radian);
        rb.linearVelocity = new Vector2(xVelocity * startingSpeed, yVelocity * startingSpeed);
    }

    public void ResetBall()
    {
        rb.linearVelocity = Vector2.zero; // 속도 0!
        rb.position = startingPosition;   // 원래 위치로!
        LaunchBall(); // 다시 출발!
    }
}