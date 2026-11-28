using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerController : NetworkBehaviour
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
        if (IsOwner)
        {
            Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
            transform.Translate(new Vector3(0, 0, moveInput.y * walkSpeed * Time.deltaTime));
            transform.Rotate(new Vector3(0, moveInput.x * turnSpeed * Time.deltaTime, 0));
        }
    }
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            transform.position = new Vector3(Random.Range(-20f, 20f), 1f, Random.Range(-20f, 20f));
        }
    }
}
