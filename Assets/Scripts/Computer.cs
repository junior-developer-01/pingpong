using UnityEngine;

public class Computer : MonoBehaviour
{

    public GameObject ball;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ball = GameObject.Find("Ball");
        Rigidbody2D hinge = ball.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(transform.position.x, ball.transform.position.y, 0);

    }
}



//게임 시작할 때 딱 한 번:
//    공 오브젝트를 찾아서 기억해둔다
//    AI 패들 속도를 정해둔다
//    화면 위쪽 끝 Y값을 정해둔다 (예: 4)
//    화면 아래쪽 끝 Y값을 정해둔다 (예: -4)

//매 프레임마다 계속 반복 (Update):
//    공의 현재 위치를 읽는다 (ball.transform.position)
    
//    공의 Y위치를 향해 SmoothDamp로 부드럽게 이동한다
    
//    이동한 Y위치가 화면 밖으로 나가지 않도록
//    Mathf.Clamp로 위아래 끝값 사이로 제한한다
    
//    제한된 위치로 AI 패들의 위치를 업데이트한다
