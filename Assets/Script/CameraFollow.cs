using UnityEngine;
using UnityEngine.InputSystem;
using Fusion;

public class CameraFollow : MonoBehaviour
{
    [Header("FPS Settings")]
    public float mouseSensitivity = 220f;
    public float minPitch = -75f;
    public float maxPitch = 80f;
    public float eyeHeight = 1.65f;
    public bool lockCursorOnStart = true;
    public bool rotatePlayerBody = true;

    private Transform _target;
    private Camera _mainCamera;
    private float _yaw;
    private float _pitch;
    private bool _isCursorLocked;
    private float _nextAutoAssignTime;
    private bool _externalCameraControllerDisabled;

    public Camera ActiveCamera => _mainCamera;

    private void Start()
    {
        _mainCamera = Camera.main;
        if (_mainCamera == null)
            Debug.LogError("[CameraFollow] Khong co Main Camera (tag MainCamera).");

        // Keep cursor available before the local player is spawned/assigned.
        SetCursorLock(false);
    }

    private void LateUpdate()
    {
        HandleCursorToggle();

        if (_mainCamera == null)
            _mainCamera = Camera.main;

        if (_target == null)
            TryAutoAssignLocalPlayer();

        if (_target == null || _mainCamera == null) return;

        UpdateRotation();
        UpdateCameraTransform();
    }

    private void TryAutoAssignLocalPlayer()
    {
        if (Time.unscaledTime < _nextAutoAssignTime) return;
        _nextAutoAssignTime = Time.unscaledTime + 0.5f;

        var networkObjects = FindObjectsByType<NetworkObject>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (var networkObject in networkObjects)
        {
            if (!networkObject.HasInputAuthority) continue;
            AssignCamera(networkObject.transform);
            return;
        }
    }

    private void HandleCursorToggle()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetCursorLock(!_isCursorLocked);
        }
    }

    private void SetCursorLock(bool shouldLock)
    {
        _isCursorLocked = shouldLock;
        Cursor.lockState = shouldLock ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !shouldLock;
    }

    private void UpdateRotation()
    {
        if (Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float deltaTime = Time.deltaTime;

        _yaw += mouseDelta.x * mouseSensitivity * deltaTime;
        _pitch -= mouseDelta.y * mouseSensitivity * deltaTime;
        _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

        if (rotatePlayerBody)
        {
            _target.rotation = Quaternion.Euler(0f, _yaw, 0f);
        }
    }

    private void UpdateCameraTransform()
    {
        DisableExternalCameraControllers();

        // Camera chỉ theo player root position + eyeHeight, không bị ảnh hưởng bởi hand/arm animation
        Vector3 eyePosition = new Vector3(_target.position.x, _target.position.y + eyeHeight, _target.position.z);
        Quaternion cameraRotation = Quaternion.Euler(_pitch, _yaw, 0f);

        _mainCamera.transform.SetPositionAndRotation(eyePosition, cameraRotation);
    }

    private void DisableExternalCameraControllers()
    {
        if (_externalCameraControllerDisabled || _mainCamera == null) return;

        // Disable CinemachineBrain if present so it does not overwrite manual FPS camera updates.
        var cinematicBrain = _mainCamera.GetComponent("CinemachineBrain") as UnityEngine.Behaviour;
        if (cinematicBrain != null && cinematicBrain.enabled)
        {
            cinematicBrain.enabled = false;
            Debug.Log("[CameraFollow] Da tat CinemachineBrain de camera FPS follow local player.");
        }

        _externalCameraControllerDisabled = true;
    }

    public void AssignCamera(Transform playerTransform)
    {
        if (playerTransform == null)
        {
            Debug.LogError("[CameraFollow] playerTransform NULL, khong the gan camera.");
            return;
        }

        _target = playerTransform;
        _yaw = _target.eulerAngles.y;
        _pitch = 0f;

        if (lockCursorOnStart)
            SetCursorLock(true);

        UpdateCameraTransform();
        Debug.Log($"[CameraFollow] Da gan FPS camera cho: {playerTransform.name}");
    }
}
