using System.Collections;
using System.Collections.Generic;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;

public class Laura_Movement : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public float crouchSpeed;
    public float climbSpeed;
    private Rigidbody2D Rigidbody2D;
    private Animator animator;
    private float Horizontal;
    private float Vertical;
    private bool isGrounded;
    private bool isCrouching;
    private bool isOnLadder;
    private bool isClimbing;    

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Horizontal = Input.GetAxisRaw("Horizontal");
        Vertical = Input.GetAxisRaw("Vertical");

        //ladder system
        if(isOnLadder)
        {

            if(Vertical != 0)
            {
                isClimbing = true;
                animator.SetBool("isClimbing",true);
            }
            else if (isClimbing && Vertical == 0)
            {
                animator.SetBool("isClimbing",true);
                animator.speed = 0;
            }

            //salir de la animacion
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ExitLadder();
            }

        }
        else
        {
            animator.speed = 1;

            //agacharse si no esta en escalera
            if(Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                
                if(!isOnLadder)
                {
                    isCrouching = true;
                    animator.SetBool("isCrouching",true);
                }

            }
            else
            {
                isCrouching = false;
                animator.SetBool("isCrouching",false);
            }

        }

        //check movement != 0
        if (Horizontal != 0 && isGrounded && !isCrouching)
        {
            animator.SetBool("is_walking", true);

            //update sprite direction
            if (Horizontal > 0)
                transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            else if (Horizontal < 0)
                transform.localScale = new Vector3(-0.1f, 0.1f, 0.1f);

        }
        else
        {
            animator.SetBool("is_walking", false);
        }

        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            Jump();
        }

        if (Input.GetKey(KeyCode.P))
        {
            isCrouching = true;
            animator.SetBool("isPerreando",true);
        }
        else
        {
            isCrouching = false;
            animator.SetBool("isPerreando",false);
        }

        if (Input.GetKey(KeyCode.LeftControl))
        {
            isCrouching = true;
            animator.SetBool("isCrouching",true);
        }
        else
        {
            isCrouching = false;
            animator.SetBool("isCrouching",false);
        }
    }

    

    private void Jump()
    {
        Rigidbody2D.AddForce(Vector2.up * jumpForce);
        animator.SetTrigger("jump");

    }

    private void ExitLadder()
    {
        isClimbing = false;
        isOnLadder = false;
        animator.SetBool("isClimbing",false);
        animator.speed = 1;
        Rigidbody2D.gravityScale = 1;
        Jump();
    }

    private void FixedUpdate()
    {

        if(isClimbing)
        {
            //Ladder movement
            Rigidbody2D.gravityScale = 0;
            Rigidbody2D.linearVelocity = new Vector2(Horizontal * climbSpeed, Vertical * climbSpeed);
        }
        else
        {
            //Normal movement
            Rigidbody2D.gravityScale = 1;
            float currrentSpeed = isClimbing ? crouchSpeed : speed;
            Rigidbody2D.linearVelocity = new Vector2(Horizontal * currrentSpeed, Rigidbody2D.linearVelocity.y);
        }

        Rigidbody2D.linearVelocity = new Vector2(Horizontal * speed, Rigidbody2D.linearVelocity.y);
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("isGrounded",true);
        }
    }

    private void OCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            animator.SetBool("isGrounded",false);
        }
    }

    //ladder detect
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Ladder"))
        {
            isOnLadder = true;
        }
    }

    //ladder exit detect
    private void OnTriggerExit2D(Collider2D collision)
    {
        isOnLadder = false;
        isClimbing = false;
        animator.SetBool("isClimbing",false);
        animator.speed = 1;
        Rigidbody2D.gravityScale = 1;
    }


}
