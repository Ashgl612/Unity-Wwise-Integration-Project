using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[AddComponentMenu("Control Script/FPS Input")]
public class FPSInput : MonoBehaviour
{
    [Header("Movement Attributes")]
    [SerializeField, Range(1.0f, 10.0f)] private float _speed = 5.0f;
    [SerializeField, Range(1.0f, 15.0f)] private float _sprintSpeed = 9.0f;
    [SerializeField] private float _gravity = -9.81f;

    [Header("Wwise Events")]
    [SerializeField] private AK.Wwise.Event Play_Hit;

    [Header("Wwise RTPC")]
    [SerializeField] private AK.Wwise.RTPC RTPC_PlayerSpeed;

    [Header("Hit Sound Settings")]
    [SerializeField] private float _hitCooldown = 0.5f;

    private CharacterController _controller;
    private float _currentMoveSpeed = 0.0f;
    private float _lastHitTime = -999.0f;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        bool isMoving = Mathf.Abs(inputX) > 0.01f || Mathf.Abs(inputZ) > 0.01f;
        bool isSprinting = Input.GetKey(KeyCode.LeftShift);

        if (!isMoving)
        {
            _currentMoveSpeed = 0.0f;
        }
        else if (isSprinting)
        {
            _currentMoveSpeed = _sprintSpeed;
        }
        else
        {
            _currentMoveSpeed = _speed;
        }

        float deltaX = inputX * _currentMoveSpeed;
        float deltaZ = inputZ * _currentMoveSpeed;

        Vector3 movement = new(deltaX, 0.0f, deltaZ);

        // Clamp diagonal movement
        movement = Vector3.ClampMagnitude(movement, _currentMoveSpeed);

        movement.y = _gravity;

        movement *= Time.deltaTime;

        // Convert world vector to local space.
        movement = transform.TransformDirection(movement);

        // Apply movement using the CharacterController component.
        _controller.Move(movement);

        // Send player speed to Wwise RTPC.
        if (RTPC_PlayerSpeed != null)
        {
            RTPC_PlayerSpeed.SetGlobalValue(_currentMoveSpeed);
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!hit.gameObject.CompareTag("SoundCube"))
            return;

        if (Time.time < _lastHitTime + _hitCooldown)
            return;

        if (Play_Hit != null)
        {
            Play_Hit.Post(gameObject);
        }

        _lastHitTime = Time.time;
    }
}