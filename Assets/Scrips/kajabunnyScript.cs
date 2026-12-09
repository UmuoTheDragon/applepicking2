using UnityEngine;
using UnityEngine.InputSystem;

public class kajabunnyScript : Moveable
{
    private InputAction MoveInput;
    private InputAction LookInput;
    private InputAction InteractInput;
    private InputAction SprintInput;
    private InputAction BashInput;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoveInput = InputSystem.actions.FindAction("Move");
        LookInput = InputSystem.actions.FindAction("Look");
        InteractInput = InputSystem.actions.FindAction("Interact");
        SprintInput = InputSystem.actions.FindAction("Sprint");
        BashInput = InputSystem.actions.FindAction("Bash");
    }

    // Update is called once per frame
    void Update()
    {
        //float HorizontalInput = Input.GetAxis("Horizontal");
        //float VerticalInput = Input.GetAxis("Vertical");

        //Vector3 movement = TR.forward * VerticalInput + TR.right * HorizontalInput;
        //Vector3 movement = Vector3.zero;
        //Walking
        Vector2 move = MoveInput.ReadValue<Vector2>();
        Vector3 vel = new Vector3(0, RB.linearVelocity.y, 0);

        vel += cam.transform.forward * move.y * Speed;
        vel += cam.transform.right * move.x * Speed;

        RB.linearVelocity = vel;
    }
}
