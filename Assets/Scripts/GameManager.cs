using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    int playerScore = 0;
    int computerScore = 0;
    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI computerScoreText;

    public void playerScoreFun()
    {
        playerScore = playerScore + 1;
        playerScoreText.text = playerScore.ToString();
    }

    public void computerScoreFun()
    {
        computerScore = computerScore + 1;
        computerScoreText.text = computerScore.ToString();
    }




}



//플레이어 점수 변수 (int playerScore = 0)
//    컴퓨터 점수 변수 (int computerScore = 0)

//    플레이어 점수 올리는 함수:
//        playerScore를 1 올린다
//        화면에 점수를 표시한다

//    컴퓨터 점수 올리는 함수:
//        computerScore를 1 올린다
//        화면에 점수를 표시한다