using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _lookSpeed;
    [SerializeField] private ObjectPicker _objectPicker;

    private PlayerInput _playerInput;
    private Vector2 _lookDirection;
    private Vector2 _moveDirection;

    private void Awake()
    {
        _playerInput = new PlayerInput();

        _playerInput.Player.Pickup.performed += ctx => _objectPicker.PickUp();
        _playerInput.Player.Drop.performed += ctx => _objectPicker.Drop();
        _playerInput.Player.Throw.performed += ctx => _objectPicker.Throw();
        _playerInput.Player.Click.performed += OnClick;
        _playerInput.Player.Paddle.performed += OnPaddle;
    }

    private void OnPaddle(InputAction.CallbackContext context)
    {
        print("paddle");
    }

    private void OnEnable()
    {
        _playerInput.Enable();
    }

    private void OnDisable()
    {
        _playerInput.Disable();
    }

    private void Update()
    {
        _moveDirection = _playerInput.Player.Move.ReadValue<Vector2>();
        _lookDirection = _playerInput.Player.Look.ReadValue<Vector2>();

        Look();
        Move();
    }

    private void Look()
    {
        if(_lookDirection.sqrMagnitude < 0.1f)
            return;

        float scaledLookSpeed = _lookSpeed * Time.deltaTime;
        Vector3 offset = new Vector3(-_lookDirection.y, _lookDirection.x, 0f) * scaledLookSpeed;

        transform.Rotate(offset);
    }

    private void Move()
    {
        if(_moveDirection.sqrMagnitude < 0.1f)
            return;

        float scaledMoveSpeed = _moveSpeed * Time.deltaTime;
        Vector3 offset = new Vector3(_moveDirection.x, 0f, _moveDirection.y) * scaledMoveSpeed;

        transform.Translate(offset);
    }
 
    private void OnClick(InputAction.CallbackContext context)
    {
        if(context.interaction is MultiTapInteraction)
            StartHeavyAttack();
    }

    private void StartHeavyAttack()
    {
        print("Heavy attack");
    }

    private void OnLook(InputAction.CallbackContext context)
    {
        _lookDirection = context.action.ReadValue<Vector2>();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        _moveDirection = context.action.ReadValue<Vector2>();
    }
}
