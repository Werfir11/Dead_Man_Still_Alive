using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementRB : MonoBehaviour
{
    [Header("Mocement Variables")]

    public float maxSpeed;
    public float speedMultiplier;
    public float jumpForce;
    public int extraJumpCount;
    public float currSpeed;
    public float wallSlideSpeed;
    public float speedDamping;
    public Vector2 velocity;
    public float inputHorizontal;
    public float gravityScale;
    public float slipperyForce;

    [Header("Controls")]

    public bool movementEnabled = true;
    public bool jumpEnabled = true;
    public bool gravityMultiplierEnabled = true;
    public bool facingRight = true;

    [Header("References")]

    [SerializeField] private Rigidbody rb;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private LayerMask slipperyLayer;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private CapsuleCollider playerCollider;


    [Header("Checks")]

    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform ceilingCheck;
    [SerializeField] private Transform leftCollisionCheck;
    [SerializeField] private Transform rightCollisionCheck;

    [Header("Other")]
    public float time;

    private void Start()
    {
        rb.linearDamping = speedDamping;
    }

    private void Update()
    {
        if (!movementEnabled) return;

        inputHorizontal = Input.GetAxisRaw("Horizontal");
        velocity.x = rb.linearVelocity.x;
        velocity.y = rb.linearVelocity.y;

        handleJump();

    }

    private void FixedUpdate()
    {

        handleMovement();
        handleGravity();
        handleSlippery();

    }

    private void handleMovement()
    {

        if (!movementEnabled) return;

        if(Mathf.Abs(velocity.x) < maxSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x + inputHorizontal * speedMultiplier, rb.linearVelocity.y);
        }

        currSpeed = Mathf.Abs(velocity.x);
    }

    private void handleJump()
    {

        if(!jumpEnabled) return;

        if(isGrounded() && extraJumpCount == 0){

            extraJumpCount = 1;

        }

        if (Input.GetKeyDown(KeyCode.Space))
        {

            if (isGrounded())
            {

                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            }
            else if(extraJumpCount > 0)
            {

                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                --extraJumpCount;

            }
        }
    }
    private void handleGravity()
    {

        if (!gravityMultiplierEnabled) return;

        rb.AddForce(Physics.gravity * gravityScale, ForceMode.Acceleration);

    }

    private void handleSlippery()
    {
        Transform slipperyObject = isSlippery();

        if (slipperyObject == null) return;

        float angle = slipperyObject.eulerAngles.z;

        Vector3 direction = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0);

        rb.linearVelocity += direction * slipperyForce;
    }

    private bool isGrounded()
    {

        return Physics.OverlapSphere(groundCheck.position, .2f, groundLayer).Length > 0;

    }

    private Transform isSlippery()
    {
        Collider[] slip = Physics.OverlapSphere(groundCheck.position, .2f, slipperyLayer);

        if(slip.Length == 0) return null;

        return slip[0].transform;
    }
}