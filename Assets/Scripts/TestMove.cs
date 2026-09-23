using System.Net.Http.Headers;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class TestMove : MonoBehaviour
{
    public Camera cam;
    private CharacterController characterController;
    public InputSystem_Actions input;
    public GameObject explosion;
    public AudioSource engine;
    public AudioSource gearShift;
    public AudioSource howl;
    public AudioSource explosionSound;
    private float moveSpeed;
    private float gravity = -9.41f;
    private bool grounded;
    private bool canTurnRight = true;
    private bool canTurnLeft = true;
    private bool canPress = true;
    public static bool canRide = false;
    private Vector3 velocity;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        input = new InputSystem_Actions();
        input.Enable();
    }

    void OnDisable()
    {
        input.Disable();
    }

    void Update()
    {
        Movement();
        Gravity();
    }

    void Movement()
    {
        //input
        Vector3 playerInput = Vector3.zero;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
            {
                playerInput += new Vector3(0, 0, 1);
            }

            if (Keyboard.current.sKey.isPressed)
            {
                playerInput += new Vector3(0, 0, -1);
            }

            if (Keyboard.current.aKey.isPressed)
            {
                playerInput += new Vector3(-1, 0, 0);
            }

            if (Keyboard.current.dKey.isPressed)
            {
                playerInput += new Vector3(1, 0, 0);
            }
        }

        //direction
        Vector3 cameraForward = cam.transform.forward;
        cameraForward.y = 0;
        cameraForward = cameraForward.normalized;

        Vector3 cameraRight = cam.transform.right;
        cameraRight.y = 0;
        cameraRight = cameraRight.normalized;

        if (Keyboard.current.eKey.wasPressedThisFrame && canPress)
        {
            canRide = true;

            canPress = false;
            
            engine.volume = 1f;
            howl.volume = 1f;
            gearShift.volume = 1f;
            gearShift.Play();
            engine.Play();
        }

        if (canRide == true)
        {
            moveSpeed = 25f;
            engine.pitch = 1f;

            if (playerInput.z >= 1)
            {
                engine.pitch = 1.25f;
                moveSpeed = 50f;
                howl.Play();
                gearShift.Play();
            }

            if (playerInput.z <= -1)
            {
                moveSpeed = 15f;
                engine.pitch = 0.75f;
                gearShift.Play();
            }
        }

        Vector3 finalDirection = (cameraForward * moveSpeed) + (velocity.y * Vector3.up);
        characterController.Move(finalDirection * Time.deltaTime);
        
        BikeRotation(playerInput, cameraForward);
    }

    void BikeRotation(Vector3 generalInput, Vector3 forwardDirection)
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
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.point.y > 0.8f)
        {
            canRide = false;
            this.gameObject.SetActive(false);

            explosionSound.Play();
            engine.volume = 0f;
            howl.volume = 0f;
            gearShift.volume = 0f;

            Instantiate(explosion, hit.point, Quaternion.identity);
        }
    }

    void Gravity()
    {
        grounded = characterController.isGrounded;

        if (grounded)
        {
            velocity.y += 0;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }
    }
}
