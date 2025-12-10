using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float playerSpeed = 2f;
    public float horizontalSpeed = 3f;
    public float jumpHeight = 5f;
    public float jumpForwardBoost = 1f; // forward distance added while jumping

    [Header("Movement Limits")]
    public float rightLimit;
    public float leftLimit;

    [Header("References")]
    [SerializeField] GameObject playerAnim;

    private Animator anim;

    // Jump-related variables
    private bool isJumping = false;
    private float jumpVelocity = 0f;
    private float gravity = -9.8f;
    private float originalY;

    void Start()
    {
        float startX = transform.position.x;
        leftLimit = startX - 5f;
        rightLimit = startX + 5f;

        originalY = transform.position.y;

        anim = playerAnim.GetComponent<Animator>();
        anim.Play("Running", 0);
    }

    void Update()
    {
        HandleMovement();
        HandleJump();
    }

    void HandleMovement()
    {
        float forwardDelta = playerSpeed * Time.deltaTime;

        float inputX = 0f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            inputX = 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            inputX = -1f;

        float lateralDelta = inputX * horizontalSpeed * Time.deltaTime;
        float newX = Mathf.Clamp(transform.position.x + lateralDelta, leftLimit, rightLimit);
        float appliedLateral = newX - transform.position.x;

        // Add extra forward distance if jumping
        if (isJumping)
        {
            forwardDelta += jumpForwardBoost * Time.deltaTime;
        }

        Vector3 move = new Vector3(appliedLateral, 0f, forwardDelta);
        transform.Translate(move, Space.World);
    }

    void HandleJump()
    {
        if ((Input.GetKeyDown(KeyCode.Space)||(Input.GetKey(KeyCode.UpArrow)) && !isJumping))
        {
            isJumping = true;
            jumpVelocity = Mathf.Sqrt(jumpHeight * -1.7f * gravity); // proper jump velocity
            anim.CrossFade("Jump", 0.05f);
        }

        if (isJumping)
        {
            jumpVelocity += gravity * Time.deltaTime;
            transform.Translate(Vector3.up * jumpVelocity * Time.deltaTime, Space.World);

            if (transform.position.y <= originalY)
            {
                Vector3 pos = transform.position;
                pos.y = originalY;
                transform.position = pos;

                isJumping = false;
                jumpVelocity = 0f;
                anim.CrossFade("Running", 0.1f);
            }
        }
    }
}
