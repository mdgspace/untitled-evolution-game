using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class player_movement : MonoBehaviour
{
    
        [SerializeField] private float basespeed = 5f;
        private float speed;
        private CharacterController controller;
        private InputAction moveAction;
        private InputAction sprintAction;
        private InputAction jumpaction;
        private bool is_sprinting;
        [SerializeField] private float up_gravity = -10;
        [SerializeField] private float down_gravity = -20;
        [SerializeField] private float jump_height = 1.2f;
        float vertical_velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        PlayerInput input = GetComponent<PlayerInput>();
        moveAction = input.actions["move"];
        sprintAction = input.actions["sprint"];
        jumpaction = input.actions["jump"];
        is_sprinting = false;
       
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 movement = moveAction.ReadValue<Vector2>();
        
        is_sprinting = sprintAction.IsPressed();
        
        if (is_sprinting)
        {
            speed = basespeed*2;
        }
        else
        {
            speed = basespeed;
        }

        Vector3 direction = transform.right * movement.x
                          + transform.forward * movement.y;

        direction = Vector3.ClampMagnitude(direction, 1f);


        if (jumpaction.WasPressedThisFrame() && controller.isGrounded)
        {
            vertical_velocity =  Mathf.Sqrt(jump_height * -2f * up_gravity);
            print("jump wheee");
        }

        else if (controller.isGrounded)
        {
            vertical_velocity = -1f;

            
        }
        else if (!controller.isGrounded)
        {   
            if (vertical_velocity > 0)
            {   
                vertical_velocity += up_gravity*Time.deltaTime;
            }
            else{
                vertical_velocity += down_gravity*Time.deltaTime;
            }

            
        }

        Vector3 velocity = direction* speed + Vector3.up* vertical_velocity;
        
        
        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);

        if ((flags & CollisionFlags.Above) != 0)
        {
           
            if (velocity.y > 0)
            {
                velocity.y = 0f;
            }

        }

    }
}
