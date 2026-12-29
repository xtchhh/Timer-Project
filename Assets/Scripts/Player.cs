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
    public GameObject explosion;
    private float moveSpeed = 2f;
    public static bool canRide = false;
    private Keyboard keyboard = Keyboard.current;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        moveInput = GetInputMap(keyboard);
        forwardDirection = GetMoveDirection(cam.transform.forward, moveInput.y);
        rightDirection = GetMoveDirection(cam.transform.right, moveInput.x);
        HandleRotation(keyboard, new Vector3(cam.transform.forward.x, 0f, cam.transform.forward.z), 15f, 15f);
        Debug.Log(moveSpeed);
    }

    void FixedUpdate()
    {
        HandleMovement(forwardDirection, rightDirection, moveSpeed, 1.75f);
        HandleMovement(this.transform.forward, 0.35f);
        HandleSpeed();
    }

    #region Movement
    void HandleMovement(Vector3 direction_a, Vector3 direction_b, float speed, float scalarOffset)
    {
        Vector3 forceDirection = (direction_a * speed) + (direction_b * speed / scalarOffset);
        rb.AddForce(forceDirection, ForceMode.Impulse);
    }

    void HandleMovement(Vector3 direction_a, float speed)
    {
        Vector3 forceDirection = direction_a * speed;
        rb.AddForce(forceDirection, ForceMode.Impulse);
    }

    Vector3 GetMoveDirection(Vector3 direction, float inputScalar)
    {
        Vector3 moveDirection = (direction * inputScalar);
        moveDirection.y = 0;
        moveDirection = moveDirection.normalized;

        return moveDirection;
    }

    void HandleSpeed()
    {
        switch (rb.linearVelocity.z)
        {
            case < 0f:
                moveSpeed = 0.5f;
                break;

            case > 0f:
                moveSpeed = 1.15f;
                break;
        }

        if (keyboard.shiftKey.isPressed && rb.linearVelocity.z > 0f)
        {
            moveSpeed = 3f;
        }
    }
    #endregion

    #region Input
    Vector2 GetInputMap(Keyboard input)
    {
        Vector2 inputVector = Vector2.zero;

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
    #endregion

    #region Rotation
    void HandleRotation(Keyboard input, Vector3 direction, float rotationAmount, float interpolationTimeStep)
    {
        Quaternion forwardCameraRot = Quaternion.Euler(direction);
        Quaternion zRotation = Quaternion.LookRotation(direction);

        if (input.dKey.isPressed)
        {
            Quaternion newRotation = Quaternion.Slerp(this.transform.rotation, Quaternion.AngleAxis(-rotationAmount, direction) * zRotation, interpolationTimeStep * Time.deltaTime);
            rb.rotation = newRotation;
        }

        else if (input.aKey.isPressed)
        {
            Quaternion newRotation = Quaternion.Slerp(this.transform.rotation, Quaternion.AngleAxis(rotationAmount, direction) * zRotation, interpolationTimeStep * Time.deltaTime);
            rb.rotation = newRotation;
        }

        else
        {
            rb.rotation = Quaternion.Slerp(this.transform.rotation, zRotation * Quaternion.identity, interpolationTimeStep * Time.deltaTime);
        }
    }
    #endregion

    /*void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.point.y > 0.8f)
        {
            canRide = false;
            this.gameObject.SetActive(false);

            Instantiate(explosion, hit.point, Quaternion.identity);
        }
    }*/
}
