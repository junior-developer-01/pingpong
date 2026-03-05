using UnityEngine;

public class RightGoal : MonoBehaviour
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
        gameManager.computerScoreFun();
        ball.ResetBall();
    }
}


//public class RightGoal : MonoBehaviour
//{
//    GameManager gameManager;
//    Ball ball;

//    void Start()
//    {
//        gameManager = FindFirstObjectByType<GameManager>();
//        ball = FindFirstObjectByType<Ball>(); // 공 찾기!
//    }

//    void OnTriggerEnter2D(Collider2D other)
//    {
//        gameManager.computerScoreFun();
//        ball.ResetBall(); // 골 들어갔을 때 리셋!
//    }
//}
