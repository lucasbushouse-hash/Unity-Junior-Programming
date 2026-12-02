using UnityEngine;

public class PlayerControl : MonoBehaviour
{
     private InputSystem_Actions controls;

        public float rotationSpeed =150f;

    void Awake()    
    {
        controls = new InputSystem_Actions();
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
        
        transform.Rotate(Vector3.up, forwardInput * rotationSpeed * Time.deltaTime);
    }
}