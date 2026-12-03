using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private bool playingFootstepSound = false;
    public float footstepSoundInterval = 0.5f; // Interval between footstep sounds in seconds

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();        
    }

    // Update is called once per frame
    void Update()
    {
        if(PauseController.isPaused)
        {
            rb.linearVelocity = Vector2.zero;            
            animator.SetBool("isRunning", false);
            //Stop footstep sound if any
            StopPlayFootstep();
            return;
        }

        animator.SetBool("isRunning", rb.linearVelocity.magnitude > 0);
        rb.linearVelocity = moveInput * speed;        

        //Play footstep sound if moving

        if (rb.linearVelocity.magnitude > 0 && !playingFootstepSound)
        {
            StartFootstepSFX();
        }
        else if (rb.linearVelocity.magnitude == 0)
        {
            StopPlayFootstep();
        }        
    }

    private void FixedUpdate()
    {
        if (PauseController.isPaused)
        {
            rb.MovePosition(rb.position); // Keep the player in the same position when paused
        } 

        rb.MovePosition(rb.position + moveInput * speed * Time.fixedDeltaTime);
    }

    void StartFootstepSFX()
    {        
        playingFootstepSound = true;
            
        InvokeRepeating(nameof(PlayFootstepSFX), 0f, footstepSoundInterval);        
    }

    void StopPlayFootstep()
    {
        playingFootstepSound = false;
        CancelInvoke(nameof(PlayFootstepSFX));
    }

    void PlayFootstepSFX()
    {
        SoundEffectManager.Play("Footstep", true);
    }

    public void Move(InputAction.CallbackContext context)
    {

        if(context.canceled)
        {
            animator.SetBool("isRunning", false);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }

        moveInput = context.ReadValue<Vector2>();

        if (moveInput.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }        

        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);

    }
}
