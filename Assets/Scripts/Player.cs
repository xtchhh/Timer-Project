using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("References")]
    private Camera cam;
    private Rigidbody rb;
    private Keyboard keyboard = Keyboard.current;

    [Header("Direction")]
    [SerializeField] private Vector2 moveInput;
    [SerializeField] private Vector3 rightDirection;
    [SerializeField] private float rightDirectionOffset = 1.5f;

    [Header("Speed")]
    [SerializeField] private float gearSpeed;

    [Space(1)]
    [SerializeField] private float firstGearSpeed = 0.2f;
    [SerializeField] private float secondGearSpeed = 1.15f;
    [SerializeField] private float thirdGearSpeed = 3f;
    [SerializeField] private float fourthGearSpeed = 3f;
    private bool canBrake;

    [Header("Rotation")]
    [SerializeField] private float axisRotation = 15f;
    [SerializeField] private float rotationTimeStep = 15f;

    public static bool canRide = false;

    [Header("State")]
    [SerializeField] private Gear currentGear;

    enum Gear
    {
        None,
        Idle,
        FirstGear,
        SecondGear,
        ThirdGear,
        FourthGear
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = FindAnyObjectByType<Camera>();
        gearSpeed = firstGearSpeed;
    }

    void Update()
    {
        moveInput = GetInputMap(keyboard);
        rightDirection = GetMoveDirection(cam.transform.right, moveInput.x);
        HandleRotation(keyboard, new Vector3(cam.transform.forward.x, 0f, cam.transform.forward.z), axisRotation, rotationTimeStep);

        Debug.Log(canBrake);
    }

    void FixedUpdate()
    {
        HandleMovement(new Vector3(cam.transform.forward.x, 0f, cam.transform.forward.z), rightDirection, gearSpeed, rightDirectionOffset);
        HandleSpeed();
    }

    #region Movement
    void HandleMovement(Vector3 direction_a, Vector3 direction_b, float speed, float scalarOffset)
    {
        Vector3 forceDirection = (direction_a * speed) + (direction_b * scalarOffset);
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
        if (keyboard.wKey.isPressed && rb.linearVelocity.z > 0f)
        {
            gearSpeed = secondGearSpeed;
            canBrake = true;
        }

        if (keyboard.leftShiftKey.isPressed && rb.linearVelocity.z > 0f)
        {
            gearSpeed = thirdGearSpeed;
            canBrake = true;
        }

        if (keyboard.sKey.isPressed && canBrake)
        {
            rb.AddForce(-this.transform.forward * gearSpeed * 1.5f, ForceMode.Impulse);

            if (rb.linearVelocity.z < 0f)
            {
                canBrake = false;
            }
        }

        if (moveInput.y == 0f && rb.linearVelocity.z > 0f)
        {
            gearSpeed = firstGearSpeed;
            canBrake = true;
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
    void HandleRotation(Keyboard input, Vector3 direction, float rotationAmount, float timeStep)
    {
        Quaternion zRotation = Quaternion.LookRotation(direction);

        if (input.dKey.isPressed)
            rb.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.AngleAxis(-rotationAmount, direction) * zRotation, timeStep * Time.deltaTime);

        else if (input.aKey.isPressed)
            rb.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.AngleAxis(rotationAmount, direction) * zRotation, timeStep * Time.deltaTime);

        else
            rb.rotation = Quaternion.Slerp(this.transform.rotation, zRotation * Quaternion.identity, timeStep * Time.deltaTime);
    }
    #endregion

    void HandleGears()
    {
        switch (currentGear)
        {
            case Gear.FirstGear:
                Debug.Log("eif");
                break;
        }

    }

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
