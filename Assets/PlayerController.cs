using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float turnSpeed = 180;
    public float walkSpeed = 1;

    public InputActionReference moveAction;

    // Start is called before the first frame update
    void Start()
    {
        moveAction.action.Enable();
        // Cursor.lockState = CursorLockMode.Confined;
    }

     // Update is called once per frame
    void Update()
    {
         Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
         transform.Translate(new Vector3(0, 0, moveInput.y * walkSpeed * Time.deltaTime));
         transform.Rotate(new Vector3(0, moveInput.x * turnSpeed * Time.deltaTime, 0));
    }
}
