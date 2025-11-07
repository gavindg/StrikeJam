using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    [SerializeField] private float _maxSpeed = 10f;
    [SerializeField] private float _accel = 10f;
    [SerializeField] private float _decceleration = 20f;
    [SerializeField] private float _jumpStrength = 10f;
    
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _groundedRadius = .1f;
    [SerializeField] private LayerMask _groundLayerMask;

    private Vector2 _inputDirection = Vector2.zero;
    private bool _isGrounded = false;
    private bool _jump = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector2 movementInput = context.ReadValue<Vector2>();
            _inputDirection.x = movementInput.x;
        }
        else
        {
            _inputDirection.x = 0f;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (_isGrounded && !_jump)
                _jump = true;
        }
    }

    private void GroundedCheck()
    {
        RaycastHit2D hit = Physics2D.Raycast(_groundCheck.position, Vector2.down, _groundedRadius, _groundLayerMask);
        if (hit)
        {
            _isGrounded = true;
        }
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {
        GroundedCheck();

        float velocityX;
        if (_inputDirection.x == 0f)
            velocityX = Mathf.Lerp(_rb.linearVelocity.x, 0f, Time.deltaTime * _decceleration);
        else
            velocityX = Mathf.Lerp(_rb.linearVelocity.x, _maxSpeed * _inputDirection.x, Time.deltaTime * _accel);

        _rb.linearVelocityX = velocityX;

        if (_jump)
        {
            _rb.linearVelocityY += _jumpStrength;
            _jump = false;
            _isGrounded = false;
        }
    }
}
