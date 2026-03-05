using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;

    float moveSpeed = 10;



    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float verticalInput = Input.GetAxis("Vertical");
        transform.Translate(new Vector2( 0,verticalInput) * moveSpeed * Time.deltaTime);
    }
}
