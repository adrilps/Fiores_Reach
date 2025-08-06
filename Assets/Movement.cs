    using Unity.VisualScripting;
using UnityEditor.U2D.Aseprite;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Movement : MonoBehaviour
{
    private InputAction mouseClick, mousePointer;
    private Vector3 mousePositionReference;
    public float movementCooldownDuration = 2f;
    private float nextMovementTime = 0f;
    public Vector3 playerOrientation;

    public float speed = 5f;
    void Start()
    {

        mouseClick = InputSystem.actions.FindAction("Mouse Click");
        mousePointer = InputSystem.actions.FindAction("Pointer");
        mousePositionReference = mousePointer.ReadValue<Vector2>();
        playerOrientation = new Vector3(0f, 0f, 0f);
    }

    void Update()
    {
        if (mouseClick.IsPressed())
        {
            if (Time.time >= nextMovementTime)
            {
                MoveToMouse();
                nextMovementTime = Time.time + movementCooldownDuration;

            }
            else
            {
                //Debug.Log("That action is still on cooldown");
            }
        }

    }

    void MoveToMouse()
    {
        mousePositionReference = mousePointer.ReadValue<Vector2>();
        Vector3 targetPosition = Camera.main.ScreenToWorldPoint(mousePositionReference);
        print(targetPosition);
        targetPosition.z = -1;

        Vector3 playerPos = transform.position;

        Vector3 playerMousePos = targetPosition - playerPos;

        Vector3 movementDir;

        if (playerMousePos.magnitude > speed)
        {
            playerOrientation = playerMousePos.normalized;
            movementDir = playerOrientation * speed;
        }
        else
        {
            movementDir = playerMousePos;
        }

        transform.Rotate(playerOrientation);

        transform.Translate(movementDir);
    }
}
