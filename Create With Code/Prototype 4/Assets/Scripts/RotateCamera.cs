using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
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

        float horizantalInput = moveInput.x; //Left/Right - AD
        
        transform.Rotate(Vector3.up, horizantalInput * rotationSpeed * Time.deltaTime);
    }
}
