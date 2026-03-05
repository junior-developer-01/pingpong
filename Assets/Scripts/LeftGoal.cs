
using UnityEngine;

public class LeftGoal : MonoBehaviour
{

    GameManager gameManager;
    Ball ball;
    void Start()
    {
        // GameManager를 찾아서 기억해둔다
        // 힌트: FindObjectOfType !
        gameManager = FindFirstObjectByType<GameManager>();
        ball = FindFirstObjectByType<Ball>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        gameManager.playerScoreFun();
        ball.ResetBall();
    }
}