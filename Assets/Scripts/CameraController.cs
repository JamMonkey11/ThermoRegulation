using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] float smoothStrength, lookAheadSize;
    private Vector3 cameraPosition, velocity = Vector3.zero; // Do not manually change

    private GameObject playerObject;
    private Rigidbody2D rb;

    void Start()
    {
        playerObject = PlayerLogic.objectInstance;
        rb = playerObject.GetComponent<Rigidbody2D>();
       
        cameraPosition = playerObject.transform.position;
        cameraPosition.z = -10; // Camera only sees objects with a higher Z than it 
    }
    
    void LateUpdate() // Do this last in a frame
    {
        Vector3 normalizedPlayerVelocity = new Vector3(rb.linearVelocityX, rb.linearVelocityY, 0).normalized;
        
        if(normalizedPlayerVelocity == Vector3.zero) return; // Freeze camera if player stops

        cameraPosition = playerObject.transform.position;
        cameraPosition.z = -10; // Camera only sees objects with a higher Z than it 
        cameraPosition += normalizedPlayerVelocity * lookAheadSize; // Add lookahead
    

        transform.position = Vector3.SmoothDamp(
            transform.position, 
            cameraPosition,
            ref velocity, 
            smoothStrength * Time.deltaTime
        );
    }
}
