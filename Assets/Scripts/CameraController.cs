using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] float smoothStrength, lookAheadSize;
    private Vector3 velocity = new Vector3(0,0,0); // Do not manually change
    void LateUpdate() // Do this last in a frame
    {
        GameObject playerObject = PlayerLogic.objectInstance;
        Rigidbody2D rb = playerObject.GetComponent<Rigidbody2D>();

        Vector3 cameraPosition = playerObject.transform.position;
        cameraPosition.z = -10; // Camera only sees objects with a higher Z than it 
        cameraPosition += new Vector3(rb.linearVelocityX, rb.linearVelocityY, 0) * lookAheadSize; // Add lookahead
        
        transform.position = Vector3.SmoothDamp(
            transform.position, 
            cameraPosition,
            ref velocity, 
            smoothStrength * Time.deltaTime
        );
    }
}
