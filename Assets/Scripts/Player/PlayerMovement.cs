using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Transform   PlayerCamera;

    [SerializeField] [Range(0.0f, 0.5f)]    float       mouseSmoothTime     = 0.03f;
    [SerializeField]                        bool        cursorLock          = true;
    [SerializeField]                        float       mouseSensitivity    = 3.5f;

    [SerializeField]                        float       speed               = 6.0f;
    [SerializeField] [Range(0.0f, 0.5f)]    float       moveSmoothTime      = 0.3f;
    [SerializeField]                        float       gravity             = -30f;

    [SerializeField]                        Transform   groundCheck;
    [SerializeField]                        LayerMask   ground;
    [SerializeField]                        LayerMask   road;

    public  float   jumpHeight  = 6f;
            float   velocityY;
            bool    isGrounded;
            bool    isRoaded;

    float   cameraCap;
    Vector2 currentMouseDelta;
    Vector2 currentMouseDeltaVelocity;

    CharacterController controller;
    Vector2             currentDir;
    Vector2             currentDirVelocity;
    Vector3             velocity;



    //new
    RickshawManager RickshawManager;


    void Start()
    {
        controller = GetComponent<CharacterController>();

        if(cursorLock)
        {
            Cursor.lockState    = CursorLockMode.Locked;
            Cursor.visible      = true;
        }

        //new
        RickshawManager = GetComponent<RickshawManager>();
    }


    void Update()
    {
        //new
        if(RickshawManager != null && !RickshawManager.IsRiding())
        {
            //UpdateMouse();
            UpdateMove();
        }

        UpdateMouse();

        //old
        //UpdateMouse();
        //UpdateMove();
    }
    
    private void UpdateMouse()
    {
        Vector2 targetMouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        currentMouseDelta = Vector2.SmoothDamp(currentMouseDelta, targetMouseDelta, ref currentMouseDeltaVelocity, mouseSmoothTime);

        cameraCap -= currentMouseDelta.y * mouseSensitivity;

        cameraCap = Mathf.Clamp(cameraCap, -90.0f, 90.9f);

        PlayerCamera.localEulerAngles = Vector3.right * cameraCap;

        transform.Rotate(Vector3.up * currentMouseDelta.x * mouseSensitivity);
    }


    private void UpdateMove()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, ground);

        /*
        if(!isGrounded)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, road);
        }
        */

        isRoaded = Physics.CheckSphere(groundCheck.position, 0.2f, road);

        if (isGrounded)
        {
            print("On Ground.");
        }
        else if (isRoaded)
        {
            print("On Road.");
        }
        else
        {
            print("On Air.");
        }

        Vector2 targetDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        currentDir = Vector2.SmoothDamp(currentDir, targetDir, ref currentDirVelocity, moveSmoothTime);

        velocityY += gravity * 2f * Time.deltaTime;

        velocity = (transform.forward * currentDir.y + transform.right * currentDir.x) * speed + Vector3.up * velocityY;

        controller.Move(velocity * Time.deltaTime);

        if((isGrounded || isRoaded) && Input.GetButtonDown("Jump"))
        {
            velocityY = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        if(isGrounded! && controller.velocity.y < -1f)
        {
            velocityY = -8f;
        }

        if(Input.GetKey(KeyCode.LeftShift))
        {
            speed = 15;
        }
        else
        {
            speed = 6;
        }
    }
}
