using UnityEngine;

public class PlayerControl : MonoBehaviour
{
     private InputSystem_Actions controls;
     private Rigidbody playerRb;

        public float playerSpeed =150f;

    void Awake()    
    {
        controls = new InputSystem_Actions();
        playerRb = GetComponent<Rigidbody>();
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
        
        playerRb.AddForce(Vector3.forward * forwardInput * playerSpeed * Time.deltaTime);
    }
}