using System.Linq;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class PlayerController : MonoBehaviour
{
    public Camera myCamera;
    public GameObject bodyRoot;
    public CharacterController characterController;

    private InputAction moveAction;
    private InputAction lookAction;

    private float lookPitch = 0.0f;
    private float lookYaw = 0.0f;

    [Range(1.0f, 100.0f), SerializeField]
    private float lookSensitivity = 10.0f;

    private float walkSpeed = 5.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");
;
        lookYaw = bodyRoot.transform.eulerAngles.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (!Cursor.visible) 
        {
            PerformLookInput();
        }
        PerformMoveInput();

        // Temp stuff for disabling cursor in game
        if (InputSystem.actions.FindAction("Cancel").IsPressed())
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        } 

        if (InputSystem.actions.FindAction("Click").IsPressed())
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    private void PerformLookInput()
    {
        var lookInput = lookAction.ReadValue<Vector2>();
        lookPitch = Mathf.Clamp(lookPitch + -lookInput.y * lookSensitivity * Time.deltaTime, -90.0f, 90.0f);
        lookYaw = (lookYaw + lookInput.x * lookSensitivity * Time.deltaTime + 360.0f) % 360.0f;

        myCamera.transform.localRotation = Quaternion.AngleAxis(lookPitch, Vector3.right);
        bodyRoot.transform.localRotation = Quaternion.AngleAxis(lookYaw, Vector3.up);
    }

    private void PerformMoveInput()
    {
        var moveInput = moveAction.ReadValue<Vector2>();
        characterController.SimpleMove((transform.forward * moveInput.y + transform.right * moveInput.x) * walkSpeed);
    }


}
