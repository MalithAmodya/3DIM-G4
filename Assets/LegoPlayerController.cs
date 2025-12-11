using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class LegoPlayerController : MonoBehaviour
{
    public float speed = 3f;           // Player movement speed
    public Animator animator;          // Assign your Animator here
    public float gravity = 20.0f;      // Downward acceleration for gravity
    private Vector3 moveDirection = Vector3.zero;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 1️⃣ Get input
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        bool isMoving = (h != 0 || v != 0); // Check if any input is pressed

        // ... (Movement and Gravity Logic remains the same) ...
        
        if (controller.isGrounded)
        {
            Vector3 inputMovement = new Vector3(h, 0, v);
            
            moveDirection = transform.TransformDirection(inputMovement);
            moveDirection *= speed;
            moveDirection.y = 0; 
        }

        moveDirection.y -= gravity * Time.deltaTime;
        controller.Move(moveDirection * Time.deltaTime);

        // 4️⃣ Rotation and Animation (Updated)
        if (isMoving) 
        {
            // Calculate the direction of movement (ignoring Y for rotation)
            Vector3 movementVector = new Vector3(h, 0, v);

            // Rotate towards the movement direction
            if (movementVector.magnitude > 0.1f)
            {
                // Smoothly rotate the character towards the direction of movement
                Quaternion targetRotation = Quaternion.LookRotation(movementVector);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
            }

            // START THE WALKING ANIMATION
            if (animator != null)
            {
                // Set the boolean to true when moving
                animator.SetBool("IsWalking", true); 
                animator.speed = 1f;
            }
        }
        else // Character is idle
        {
            // STOP THE WALKING ANIMATION
            if (animator != null)
            {
                // Set the boolean to false when idle
                animator.SetBool("IsWalking", false);
            }
        }
    }
}