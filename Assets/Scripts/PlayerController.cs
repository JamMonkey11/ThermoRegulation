using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Global singleton for player, can be got in all MonoBehaviour scripts
    public static PlayerController instance {get; private set;}

    public Vector2 movementSpeed;
    public GameObject projectile;

    private Rigidbody2D rb;
    private Vector2 movementDirection;
    private Vector3 mouseScreenPosition, mouseWorldPosition;

    // Input events get called when a action is started, changed or ended
    public void OnMove(InputAction.CallbackContext context)
    {
        // Set movement direction to the input vector2
        movementDirection = context.ReadValue<Vector2>();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if(context.started) // If the player is starting attack...
        {
            mouseScreenPosition = context.ReadValue<Vector2>(); // Value in pixels
            mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition); // Value in world coordinates
            Vector3 mouseRelativePosition = mouseWorldPosition - transform.position;
            float lookDirection = Mathf.Atan2(mouseRelativePosition.y, mouseRelativePosition.x) * Mathf.Rad2Deg;

            GameObject newProjectile = Instantiate(
                projectile, transform.position, 
                Quaternion.AngleAxis(lookDirection, Vector3.forward)
            );
        }
    }


    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }else
        {
            Debug.Log("Two players in one scene, something has gone wrong!");
        }

        rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = movementDirection * movementSpeed;
    }
}
