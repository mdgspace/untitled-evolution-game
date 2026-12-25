using UnityEngine;
using UnityEngine.InputSystem;

public class player_look : MonoBehaviour
{

    public Transform camera;
    public float sensitivity =0.5f;

    private InputAction lookAction;
    private float pitch = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        lookAction = playerInput.actions["look"];


        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible=false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Cursor.visible)
            {return;
            }

        Vector2 mousedelta = lookAction.ReadValue<Vector2>();

        float mousex = mousedelta.x * sensitivity;
        float mousey = mousedelta.y * sensitivity;


        transform.Rotate(Vector3.up* mousex);
        pitch -=mousey;

        pitch = Mathf.Clamp(pitch, -90f, 90f);

        camera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        
    }
}
