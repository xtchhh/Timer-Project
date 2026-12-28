using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Camera cam;
    private Rigidbody rb;
    private Vector2 moveInput;
    private Vector3 rightDirection;
    private Vector3 forwardDirection;
    private Vector3 finalDirection;
    public GameObject explosion;
    private float moveSpeed = 2f;
    private float gravity = -9.41f;
    private bool grounded;
    private bool canTurnRight = true;
    private bool canTurnLeft = true;
    private bool canPress = true;
    public static bool canRide = false;
    private Keyboard keyboard = Keyboard.current;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        moveInput = GetInputMap(ref keyboard);
        forwardDirection = GetMoveDirection(cam.transform.forward, ref moveInput.y);
        finalDirection = forwardDirection;
        HandleRotation(new Vector3(cam.transform.forward.x, 0f, cam.transform.forward.z));
    }

    void FixedUpdate()
    {
        HandleMovement(ref finalDirection, moveSpeed);
    }

    Vector2 GetInputMap(ref Keyboard input)
    {
        Vector2 inputVector = Vector3.zero;

        try
        {
            if (input.wKey.isPressed)
                inputVector += new Vector2(0, 1);

            if (input.sKey.isPressed)
                inputVector += new Vector2(0, -1);

            if (input.aKey.isPressed)
                inputVector += new Vector2(-1, 0);

            if (input.dKey.isPressed)
                inputVector += new Vector2(1, 0);
        }
        catch (NullReferenceException ex)
        {
            Debug.Log("No keyboard detected: " + ex);
        }

        return inputVector;
    }

    Vector3 GetMoveDirection(Vector3 direction, ref float inputScalar)
    {
        Vector3 moveDirection = (direction * inputScalar).normalized;
        moveDirection.y = 0;

        return moveDirection;
    }

    void HandleMovement(ref Vector3 direction, float speed)
    {
        rb.AddForce(direction * speed, ForceMode.Impulse);
    }

    void HandleRotation(Vector3 direction)
    {
        rb.rotation = Quaternion.LookRotation(direction);
    }

    /*void BikeRotation(Vector3 generalInput, Vector3 forwardDirection)
    {
        Quaternion forwardCameraRot = Quaternion.Euler(forwardDirection);

        Quaternion zRotation = Quaternion.LookRotation(forwardDirection);

        Vector2 mouse = input.Player.Look.ReadValue<Vector2>();
        Debug.Log(mouse.x);
        Debug.Log(canTurnRight);
        Debug.Log(canTurnLeft);
        Debug.Log(characterController.velocity.z);

        if (mouse.x > 0.1 || canTurnRight == true && generalInput.x > 0.1)
        {
            Quaternion newRotation = Quaternion.Slerp(this.transform.rotation, Quaternion.AngleAxis(-45, forwardDirection) * zRotation, 15 * Time.deltaTime);
            this.transform.rotation = newRotation;
            canTurnLeft = false;
        }

        if (mouse.x < -0.1 || canTurnLeft == true && generalInput.x < -0.1)
        {
            Quaternion newRotation = Quaternion.Slerp(this.transform.rotation, Quaternion.AngleAxis(45, forwardDirection) * zRotation, 15 * Time.deltaTime);
            this.transform.rotation = newRotation;
            canTurnRight = false;
        }

        if (generalInput.x == 0)
        {
            canTurnLeft = true;
            canTurnRight = true;
            this.transform.rotation = Quaternion.Slerp(this.transform.rotation, zRotation * Quaternion.identity, 15 * Time.deltaTime);
        }
    }*/

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.point.y > 0.8f)
        {
            canRide = false;
            this.gameObject.SetActive(false);

            Instantiate(explosion, hit.point, Quaternion.identity);
        }
    }
}
