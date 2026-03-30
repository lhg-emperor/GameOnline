using UnityEngine;
using Fusion;

/// <summary>
/// Gắn script này vào Player Prefab.
/// Player Prefab phải có NetworkObject component.
/// </summary>
public class PlayerSetup : MonoBehaviour
{
    [Header("First Person Weapon")]
    public GameObject firstPersonWeaponPrefab;
    public Vector3 weaponLocalPosition = new Vector3(0.34f, -0.2f, 0.55f);
    public Vector3 weaponLocalEulerAngles = new Vector3(0f, 180f, 0f);
    public Vector3 weaponLocalScale = Vector3.one;

    [Header("Left Click Fire Pose")]
    public Vector3 weaponFireLocalPosition = new Vector3(0f, -0.18f, 0.36f);
    public Vector3 weaponFireLocalEulerAngles = new Vector3(0f, 180f, 0f);

    [Header("Right Click Aim Pose")]
    public Vector3 weaponAimLocalPosition = new Vector3(0f, -0.18f, 0.36f);
    public Vector3 weaponAimLocalEulerAngles = new Vector3(0f, 180f, 0f);

    public float poseTransitionSpeed = 12f;

    [Header("Fire Shake")]
    public float fireShakeFrequency = 9f;
    public float fireShakePosX = 0.01f;
    public float fireShakePosY = 0.007f;
    public float fireShakePosZ = 0.012f;
    public float fireShakeRotX = 1.2f;
    public float fireShakeRotZ = 1.5f;

    [Header("Move Bob")]
    public float moveBobFrequency = 5.5f;
    public float moveBobPosX = 0.008f;
    public float moveBobPosY = 0.006f;
    public float moveBobRotZ = 0.7f;
    public float moveBobSmooth = 8f;

    private GameObject _spawnedWeapon;

    /// <summary>
    /// Được gọi sau khi Player được spawn.
    /// Chỉ owner (HasInputAuthority) mới thiết lập camera.
    /// </summary>
    public void SetupCamera()
    {
        var networkObject = GetComponent<NetworkObject>();
        if (networkObject == null)
        {
            Debug.LogError("[PlayerSetup] Thiếu NetworkObject trên Player Prefab.");
            return;
        }

        Debug.Log($"[PlayerSetup] SetupCamera called. HasInputAuthority={networkObject.HasInputAuthority}");

        // Chỉ thiết lập camera cho người chơi sở hữu object này
        if (!networkObject.HasInputAuthority) return;

        CameraFollow cameraFollow = UnityEngine.Object.FindFirstObjectByType<CameraFollow>();
        if (cameraFollow != null)
        {
            Debug.Log("[PlayerSetup] Tìm thấy CameraFollow, đang gán camera...");
            cameraFollow.AssignCamera(transform);
            AttachWeaponToCamera(cameraFollow.ActiveCamera != null ? cameraFollow.ActiveCamera.transform : Camera.main != null ? Camera.main.transform : null);
        }
        else
        {
            Debug.LogError("[PlayerSetup] KHÔNG tìm thấy CameraFollow trong scene! " +
                           "Hãy đảm bảo có một GameObject mang script CameraFollow.");
        }
    }

    private void AttachWeaponToCamera(Transform cameraTransform)
    {
        if (firstPersonWeaponPrefab == null) return;
        if (cameraTransform == null)
        {
            Debug.LogWarning("[PlayerSetup] Chua tim thay camera de gan sung.");
            return;
        }

        if (_spawnedWeapon != null)
            Destroy(_spawnedWeapon);

        _spawnedWeapon = Instantiate(firstPersonWeaponPrefab, cameraTransform);
        _spawnedWeapon.transform.SetLocalPositionAndRotation(
            weaponLocalPosition,
            Quaternion.Euler(weaponLocalEulerAngles)
        );
        _spawnedWeapon.transform.localScale = weaponLocalScale;

        var viewmodelController = _spawnedWeapon.GetComponent<WeaponViewmodelController>();
        if (viewmodelController == null)
            viewmodelController = _spawnedWeapon.AddComponent<WeaponViewmodelController>();

        viewmodelController.playerCtrl = GetComponent<PlayerCtrl>();

        viewmodelController.Configure(
            weaponLocalPosition,
            weaponLocalEulerAngles,
            weaponFireLocalPosition,
            weaponFireLocalEulerAngles,
            weaponAimLocalPosition,
            weaponAimLocalEulerAngles,
            poseTransitionSpeed,
            fireShakeFrequency,
            fireShakePosX,
            fireShakePosY,
            fireShakePosZ,
            fireShakeRotX,
            fireShakeRotZ,
            moveBobFrequency,
            moveBobPosX,
            moveBobPosY,
            moveBobRotZ,
            moveBobSmooth
        );
    }
}
