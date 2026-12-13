using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 movementDirection;
    private Vector3 mouseScreenPosition, mouseWorldPosition;

    public bool interactKeyHeld;

    public GameObject weaponVisual;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    public static PlayerController instance {get; private set;}

    // Input events get called when a action is started, changed or ended
    public void OnMove(InputAction.CallbackContext context)
    {
        // Set movement direction to the input vector2
        movementDirection = context.ReadValue<Vector2>();

        animator.SetBool("isRunning", movementDirection != Vector2.zero);
        animator.SetFloat("runSpeed", PlayerLogic.logicInstance.statsObject.movementSpeed);
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if(context.started && PlayerLogic.logicInstance.attackTime <= Time.time) // If the player is & can start an attack...
        {
            mouseScreenPosition = context.ReadValue<Vector2>(); // Value in pixels
            mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition); // Value in world coordinates
            Vector3 mouseRelativePosition = mouseWorldPosition - transform.position;
            float lookDirection = Mathf.Atan2(mouseRelativePosition.y, mouseRelativePosition.x) * Mathf.Rad2Deg;
            // Handle projectile shooting in PlayerLogic
            PlayerLogic.logicInstance.ShootProjectile(Quaternion.AngleAxis(lookDirection, Vector3.forward));
            PlayerLogic.logicInstance.DoAttackUpgrades(Quaternion.AngleAxis(lookDirection, Vector3.forward));
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        mouseScreenPosition = context.ReadValue<Vector2>(); // Value in pixels
        mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition); // Value in world coordinates
        Vector3 mouseRelativePosition = mouseWorldPosition - transform.position;
        float lookDirection = Mathf.Atan2(mouseRelativePosition.y, mouseRelativePosition.x) * Mathf.Rad2Deg;

        weaponVisual.transform.rotation = Quaternion.AngleAxis(lookDirection, Vector3.forward);
        weaponVisual.transform.position = transform.position + weaponVisual.transform.right * 0.75f;
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.started) interactKeyHeld = true;
        if(context.canceled) interactKeyHeld = false;
        // Interactions can be done with triggers, put that here
    }
    public void UpdateWeaponVisuals()
    {
        // Incredible coding
        weaponVisual.GetComponent<SpriteRenderer>().sprite = PlayerLogic.logicInstance.projectile.GetComponent<ProjectileLogic>().weaponSprite;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = this.GetComponent<SpriteRenderer>();

        if(instance == null)  instance = this;
    }
    private void Start()
    {
        UpdateWeaponVisuals();
    }
    private void FixedUpdate()
    {
        // Move player in direction (evil magic number, I know)
        rb.AddForce(movementDirection * PlayerLogic.logicInstance.statsObject.movementSpeed * 25);
        
        // Fix for camera reasons
        if(movementDirection == Vector2.zero) rb.linearVelocity = Vector2.zero;

        if(rb.linearVelocity.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if(rb.linearVelocity.x > 0)
        {
            spriteRenderer.flipX = false;
        }
    }
}
