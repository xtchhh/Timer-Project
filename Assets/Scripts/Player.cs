using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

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
    [SerializeField] private float firstGearSpeed = 0.2f;
    [SerializeField] private float secondGearSpeed = 1.15f;
    [SerializeField] private float thirdGearSpeed = 3f;
    [SerializeField] private float fourthGearSpeed = 3f;

    [Header("Rotation")]
    [SerializeField] private float axisRotation = 15f;
    [SerializeField] private float rotationTimeStep = 15f;

    public bool isRiding { get; private set; } = false;
    public bool canStartEngine { get; private set; } = true;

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
        rb.isKinematic = true;
    }

    void Update()
    {
        moveInput = GetInputMap(keyboard);
        rightDirection = GetMoveDirection(cam.transform.right, moveInput.x);
        HandleRotation(keyboard, new Vector3(cam.transform.forward.x, 0f, cam.transform.forward.z), axisRotation, rotationTimeStep);
        HandleSpeed();
        StartEngine(30f, keyboard.eKey);
    }

    void FixedUpdate()
    {
        HandleMovement(new Vector3(cam.transform.forward.x, 0f, cam.transform.forward.z), rightDirection, gearSpeed, rightDirectionOffset);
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
        if (keyboard.wKey.isPressed)
        {
            gearSpeed = secondGearSpeed;
        }

        if (keyboard.leftShiftKey.isPressed)
        {
            gearSpeed = thirdGearSpeed;
        }

        if (keyboard.sKey.isPressed)
        {
            gearSpeed = 0.25f;
        }

        if (moveInput.y == 0f)
        {
            gearSpeed = firstGearSpeed;
        }
    }

    void StartEngine(float displaceScalar, KeyControl startKey)
    {
        if (startKey.wasPressedThisFrame && canStartEngine)
        {
            transform.Translate(Vector3.up * displaceScalar * Time.deltaTime, Space.World);
            rb.isKinematic = false;
            canStartEngine = false;
            isRiding = true;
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

    #region Collision

    void HandleCollision(Collision c, float xOffset, float zOffset)
    {
        float x = c.GetContact(0).normal.x * xOffset;
        float z = c.GetContact(0).normal.z * zOffset;

        Vector3 collisionNormal = new Vector3(x, 0, z);

        rb.AddForce(collisionNormal, ForceMode.Impulse);
    }

    void OnCollisionEnter(Collision collision)
    {
        HandleCollision(collision, 15f, gearSpeed * 14f);
    }

    #endregion
}
