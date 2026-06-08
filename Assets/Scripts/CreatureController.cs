using UnityEngine;
using UnityEngine.InputSystem;

public class CreatureController : MonoBehaviour
{
    
    [SerializeField] private CharacterController characterController;
    private InputAction moveAction;
    private InputAction jumpAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    // Update is called once per frame
    void Update()
    {
        move(moveAction.ReadValue<Vector2>(), Time.deltaTime);
        
    }

    void move(Vector2 inputVector, float deltaTime)
    {
        Vector3 move = new Vector3(inputVector.x, 0, inputVector.y);
        characterController.Move(move * deltaTime);
        
    }
}
