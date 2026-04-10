using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;
    private PlayerControls playerControls;
    private Vector2 movement;
    private Transform pos;
    private Rigidbody2D rb;
    private Animator myAnimator;
    private SpriteRenderer sr;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void Awake()
    {
        playerControls = new PlayerControls();
        rb = GetComponent<Rigidbody2D>();
        pos = GetComponent<Transform>();
        myAnimator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }
    // Update is called once per frame
    private void Update()
    {
        PlayerInput();
        AdjustPlayerFacingRotation();
    }
    private void FixedUpdate()
    {
        Move();
    }
    private void PlayerInput()
    {
        movement = playerControls.Movement.Move.ReadValue<Vector2>();//gets the new Vector2 values through the action map inputs (Move)
        Debug.Log(movement.x);
        myAnimator.SetFloat("moveX", movement.x);//movement value from the action map binding it to my animator parameter x and y
        myAnimator.SetFloat("moveY", movement.y); 
    }

    private void Move()
    {//Time.fixedDeltaTime manages the physics ticks to make them constant and independent from the game's framerate 
        rb.MovePosition(rb.position + movement * (moveSpeed * Time.fixedDeltaTime));

    }
    private void AdjustPlayerFacingRotation()//Flipping sprite renderer
    {
        Vector3 mousePos = Input.mousePosition;
        Vector3 playerPos = Camera.main.WorldToScreenPoint(transform.position); 

        if (movement.x <= -0.1)
        {
            sr.flipX = true;
        } else if (movement.x >= 0.1)
        {
            sr.flipX = false;
        }

        if (mousePos.x < playerPos.x)
        {
            sr.flipX = true; // mira izquierda
        }
        else
        {
            sr.flipX = false; // mira derecha
        }
    }
}
