using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    public float speed;
    public float jump;


    private float move;
    private bool isOnFloor;
    private bool isMoving;

    public Animator anim;
    public SpriteRenderer sprite;
    public Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        move = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector3(move * speed, rb.linearVelocityY);

        if (Input.GetButtonDown("Jump") && isOnFloor)
        {
            rb.AddForce(new Vector2(rb.linearVelocityX, jump));
            isOnFloor = false;
        }

        if (move > 0)
        {
            isMoving = true;
            sprite.flipX = false;
        }
        else if (move < 0)
        {
            isMoving = true;
            sprite.flipX = true;
        }
        else
        {
            isMoving = false;
        }


        anim.SetBool("isMoving", isMoving);

        anim.SetBool("isOnFloor", isOnFloor);








    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isOnFloor = true;
        }
    }






}
