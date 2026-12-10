using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    //PlayerAttack playerAttack;
    //Player_Inputs playerInputs;
    [SerializeField] Animator _anim;
    [SerializeField] CharacterController _cc;
    [SerializeField] Transform _camera;

    [Header("Movement")]
    public float moveSpeed = 6f;
    [SerializeField] private float turnSmoothVelocity;
    public float turnSpeed = 0.1f;
    [SerializeField] Vector2 moveInput;

    [Header("Player Gravity")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float playerGravity = -12;

    [Header("Booleans")]
    [SerializeField] private bool isGrounded;

    private void Awake()
    {
        //playerInputs = new Player_Inputs
        _cc = GetComponent<CharacterController>();
        _anim = GetComponent<Animator>();
        _camera = Camera.main.transform;
    }

    //private void OnEnable() => playerInputs.Enable();
    //private void OnDisable() => playerInputs.Disable();

    private void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);
        HandleInputs();
        HandleMovement();
    }

    void HandleInputs()
    {
        /*
         
         moveInput = playerInputs.Player.Move.ReadValue<Vector2>();

         */
    }

    void HandleMovement()
    {
        Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y).normalized;

       

        float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg + _camera.eulerAngles.y;
        float _angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSpeed);
        transform.rotation = Quaternion.Euler(0f, _angle, 0f);
        Vector3 newDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

        if (moveDirection.magnitude < 0.1) newDirection = Vector3.zero;
        _cc.Move(newDirection * moveSpeed * Time.deltaTime);
    }
}
