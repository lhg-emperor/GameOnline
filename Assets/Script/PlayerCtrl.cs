using UnityEngine;
using UnityEngine.InputSystem;
using Fusion;

public class PlayerCtrl : NetworkBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float rotateSpeed = 12f;

    private CharacterController _cc;
    private float _velocityY;

    // Cache input giữa các frame
    private Vector2 _moveInput;
    private bool _jumpInput;
    private bool _fireInput;

    [Networked] public NetworkBool IsFiring { get; set; }

    public override void Spawned()
    {
        _cc = GetComponent<CharacterController>();
    }

    // Đọc input mỗi frame (chỉ owner)
    void Update()
    {
        if (!HasInputAuthority) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        float h = 0f, v = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  h = -1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h =  1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  v = -1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    v =  1f;

        _moveInput = new Vector2(h, v);

        if (kb.spaceKey.wasPressedThisFrame)
            _jumpInput = true;

        var mouse = Mouse.current;
        _fireInput = mouse != null && mouse.leftButton.isPressed;
    }

    // Áp dụng di chuyển trong Fusion tick — không bị ghi đè bởi mạng
    public override void FixedUpdateNetwork()
    {
        if (!HasInputAuthority) return;

        Vector3 moveDirection;
        var mainCamera = Camera.main;

        if (mainCamera != null)
        {
            var cameraForward = Vector3.ProjectOnPlane(mainCamera.transform.forward, Vector3.up).normalized;
            var cameraRight = Vector3.ProjectOnPlane(mainCamera.transform.right, Vector3.up).normalized;

            if (cameraForward.sqrMagnitude < 0.0001f) cameraForward = Vector3.forward;
            if (cameraRight.sqrMagnitude < 0.0001f) cameraRight = Vector3.right;

            moveDirection = (cameraRight * _moveInput.x + cameraForward * _moveInput.y).normalized;
        }
        else
        {
            moveDirection = new Vector3(_moveInput.x, 0f, _moveInput.y).normalized;
        }

        Vector3 move = moveDirection * moveSpeed;

        if (moveDirection.sqrMagnitude > 0.0001f)
        {
            var targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Runner.DeltaTime);
        }

        if (_cc.isGrounded)
        {
            _velocityY = -1f;
            if (_jumpInput)
                _velocityY = jumpForce;
        }
        else
        {
            _velocityY += Physics.gravity.y * Runner.DeltaTime;
        }

        _jumpInput = false;
        IsFiring = _fireInput;
        move.y = _velocityY;
        _cc.Move(move * Runner.DeltaTime);
    }
}
