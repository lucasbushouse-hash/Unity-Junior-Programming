using UnityEngine;

public class PlayerControl : MonoBehaviour
{
     private InputSystem_Actions controls;
     private Rigidbody playerRb;
     private GameObject focalPoint;
     public bool hasPowerup = false;

        public float playerSpeed =150f;

    void Awake()    
    {
        controls = new InputSystem_Actions();
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
    }

  
    private void OnEnable()
    {
        controls.Player.Enable();
        Debug.Log(controls.Player.Move);
    }

     private void Update()
    {
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();

        float forwardInput = moveInput.y;
        
        playerRb.AddForce(focalPoint.transform.forward* forwardInput * playerSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            hasPowerup = true;
            Destroy(other.gameObject);
        }
    }

}