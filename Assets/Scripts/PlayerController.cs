using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Vector2 movementSpeed;

    private Rigidbody2D rb;
    private Vector2 movementDirection;

    // Input events get called when a action is started, changed or ended
    public void OnMove(InputAction.CallbackContext context)
    {
        // Set movement direction to the input vector2
        movementDirection = context.ReadValue<Vector2>();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if(context.started) // if the player is starting attack...
        {
            Debug.Log("Attack!");    
        }
    }


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = movementDirection * movementSpeed;
    }
}
