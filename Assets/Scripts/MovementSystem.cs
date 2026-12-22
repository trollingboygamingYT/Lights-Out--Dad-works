using System;
using UnityEngine.InputSystem;
using UnityEngine;
using static UnityEngine.Input;
using static UnityEngine.Cursor;
using static UnityEngine.Debug;

public class MovementSystem : MonoBehaviour
{
    [Header("PLAYER")]
    public int walkingSpeed = 2;
    public int sprintingSpeed = 6;
    public int jumpHeight = 2;
    public float stamina = 20f;
    public float mouseSensitivity = 100f;
    private bool isExhausted = false;
    private float recoveryTime = 10f;
    private Rigidbody rb;
    private int currentSpeed;
    [Header("MOVEMENT CHECKS")]
    public bool isGrounded = true;
    [Header("CAMERA")]
    public Transform cameraTransform;

    public float yawUp = -40f;
    public float yawDown = 40f;
    private float pitch;
    private Vector2 lookInput;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Ground")
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.tag == "Ground")
        {
            isGrounded = false;
        }
    }

    public void onLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
    // Update is called once per frame
    void Update()
    {
        currentSpeed = walkingSpeed;
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        if (Input.GetKey(KeyCode.LeftShift) && stamina > 0f && isExhausted == false) // Sprint
        {
            currentSpeed = sprintingSpeed;
            stamina -= Time.deltaTime * 10f;
            Debug.Log("Stamina: " + stamina);
        }
        else
        {
            stamina += Time.deltaTime * recoveryTime;
            Debug.Log("Stamina: " + stamina);
            if(stamina > 20f)
            {
                stamina = 20f;
            }
        }
        if(stamina > recoveryTime)
        {

            isExhausted = false;
        }
        else if (stamina <= 0f)
        {
            isExhausted = true;
        }

        if (Input.GetKey(KeyCode.W)) // Move Forward
        {
            transform.position += transform.forward * currentSpeed * Time.deltaTime;
        }

        if(Input.GetKey(KeyCode.S)) // Move Backward
        {
            transform.position -= transform.forward * currentSpeed * Time.deltaTime;
        }

        if(Input.GetKey(KeyCode.A)) // move Left
        {
            transform.position -= transform.right * currentSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.D)) // Move Right
        {
            transform.position += transform.right * currentSpeed * Time.deltaTime;
        }

        // --- JUMPING ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
        }
        transform.Rotate(Vector3.up * mouseX);

        pitch = Mathf.Clamp(pitch - mouseY, yawUp, yawDown);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
