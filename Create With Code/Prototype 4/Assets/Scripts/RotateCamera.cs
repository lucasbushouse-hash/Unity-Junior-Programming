using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
        private InputSystem_Actions controls;

    void Awake()    
    {
        controls = new InputSystem_Actions();
    }

  
    private void OnEnable()
    {
        controls.Player.Enable();
        Debug.Log(controls.Player.Move);
    }
}
