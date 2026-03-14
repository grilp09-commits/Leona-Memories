using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class CharacterMovement : MonoBehaviour
{
    private BaseLevelCotroller levelController;
    private Animator animator;
    private Rigidbody2D rb;

    [SerializeField] private float normalSpeed;
    [SerializeField] private float fastSpeed;

    private float currentSpeed;
    private float moveInput;
    private bool facingRight = true;

    [SerializeField] private EventReference footstepEvent;

    private EventInstance footstepInstance;
    private bool isPlayingFootsteps;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        Debugger.CheckNull(animator, gameObject, nameof(animator));

        rb = GetComponent<Rigidbody2D>();
        Debugger.CheckNull(rb, gameObject, nameof(rb));
    }

    private void Start()
    {
        levelController = BaseLevelCotroller.Instance;
        Debugger.CheckNull(levelController, gameObject, nameof(levelController));

        footstepInstance = RuntimeManager.CreateInstance(footstepEvent);
    }

    private void Update()
    {
        if (levelController == null || levelController.CanMove)
        {
            moveInput = Input.GetAxisRaw("Horizontal");

            if (moveInput < 0 && facingRight) Flip();
            if (moveInput > 0 && !facingRight) Flip();

            currentSpeed = moveInput != 0 ? normalSpeed : 0;
            if (moveInput != 0 && Input.GetKey(KeyCode.LeftShift))
            {
                currentSpeed = fastSpeed;
            }

            animator.SetFloat("Speed", currentSpeed);

            float velocity = rb.velocity.magnitude;

            if (velocity > 0.1f && !isPlayingFootsteps)
            {
                footstepInstance.start();
                isPlayingFootsteps = true;
            }
            else if (velocity <= 0.1f && isPlayingFootsteps)
            {
                footstepInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                isPlayingFootsteps = false;
            }

            footstepInstance.setParameterByName("Speed", velocity);
        }
        else if (!levelController.CanMove)
        {
            currentSpeed = 0;
            rb.velocity = Vector3.zero;
            animator.SetFloat("Speed", currentSpeed);

            if (isPlayingFootsteps)
            {
                footstepInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                isPlayingFootsteps = false;
            }
        }
    }

    private void FixedUpdate()
    {
        if (levelController == null || levelController.CanMove)
        {
            rb.velocity = new Vector2(moveInput * currentSpeed, rb.velocity.y);
        }
    }


    private void Flip()
    {
        facingRight = !facingRight;

        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }


    public void FlipLeft()
    {

        if (facingRight)
        {
            Vector3 theScale = transform.localScale;
            theScale.x *= -1;
            transform.localScale = theScale;
        }
    }
}
