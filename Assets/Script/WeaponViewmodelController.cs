using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponViewmodelController : MonoBehaviour
{
    public PlayerCtrl playerCtrl;
    [Header("Pose")]
    public Vector3 hipLocalPosition = new Vector3(0.34f, -0.2f, 0.55f);
    public Vector3 hipLocalEulerAngles = new Vector3(0f, 180f, 0f);
    public Vector3 fireLocalPosition = new Vector3(0f, -0.18f, 0.36f);
    public Vector3 fireLocalEulerAngles = new Vector3(0f, 180f, 0f);
    public Vector3 aimLocalPosition = new Vector3(0f, -0.18f, 0.36f);
    public Vector3 aimLocalEulerAngles = new Vector3(0f, 180f, 0f);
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

    private float _fireWeight;
    private float _aimWeight;
    private float _moveWeight;
    private float _movePhase;

    public void Configure(
        Vector3 hipPos,
        Vector3 hipEuler,
        Vector3 firePos,
        Vector3 fireEuler,
        Vector3 aimPos,
        Vector3 aimEuler,
        float transitionSpeed,
        float shakeFrequency,
        float shakePosX,
        float shakePosY,
        float shakePosZ,
        float shakeRotX,
        float shakeRotZ,
        float bobFrequency,
        float bobPosX,
        float bobPosY,
        float bobRotZ,
        float bobSmooth)
    {
        hipLocalPosition = hipPos;
        hipLocalEulerAngles = hipEuler;
        fireLocalPosition = firePos;
        fireLocalEulerAngles = fireEuler;
        aimLocalPosition = aimPos;
        aimLocalEulerAngles = aimEuler;
        poseTransitionSpeed = transitionSpeed;
        fireShakeFrequency = shakeFrequency;
        fireShakePosX = shakePosX;
        fireShakePosY = shakePosY;
        fireShakePosZ = shakePosZ;
        fireShakeRotX = shakeRotX;
        fireShakeRotZ = shakeRotZ;
        moveBobFrequency = bobFrequency;
        moveBobPosX = bobPosX;
        moveBobPosY = bobPosY;
        moveBobRotZ = bobRotZ;
        moveBobSmooth = bobSmooth;
    }

    private void OnEnable()
    {
        _fireWeight = 0f;
        _aimWeight = 0f;
        _moveWeight = 0f;
        _movePhase = 0f;
        transform.SetLocalPositionAndRotation(hipLocalPosition, Quaternion.Euler(hipLocalEulerAngles));
    }

    private void LateUpdate()
    {
        bool isAiming = GetIsAiming();
        float targetAimWeight = isAiming ? 1f : 0f;
        _aimWeight = Mathf.MoveTowards(_aimWeight, targetAimWeight, poseTransitionSpeed * Time.deltaTime);

        bool isFiring = GetIsFiring();
        // Hip-fire: vẫn bắn ở pose mặc định. Fire pose chỉ dùng khi đang aim (RMB).
        float targetFireWeight = (isFiring && isAiming) ? 1f : 0f;
        _fireWeight = Mathf.MoveTowards(_fireWeight, targetFireWeight, poseTransitionSpeed * Time.deltaTime);

        bool isMoving = IsMoveInputPressed();
        float targetMoveWeight = isMoving ? 1f : 0f;
        _moveWeight = Mathf.MoveTowards(_moveWeight, targetMoveWeight, moveBobSmooth * Time.deltaTime);

        _movePhase += Time.deltaTime * moveBobFrequency * Mathf.PI * 2f;

        Vector3 hipToAimPosition = Vector3.Lerp(hipLocalPosition, aimLocalPosition, _aimWeight);
        Quaternion hipToAimRotation = Quaternion.Slerp(Quaternion.Euler(hipLocalEulerAngles), Quaternion.Euler(aimLocalEulerAngles), _aimWeight);

        Vector3 basePosition = Vector3.Lerp(hipToAimPosition, fireLocalPosition, _fireWeight);
        Quaternion baseRotation = Quaternion.Slerp(hipToAimRotation, Quaternion.Euler(fireLocalEulerAngles), _fireWeight);

        Vector3 moveBobPosition = new Vector3(
            Mathf.Sin(_movePhase) * moveBobPosX,
            Mathf.Abs(Mathf.Cos(_movePhase)) * moveBobPosY,
            0f
        ) * _moveWeight;
        Quaternion moveBobRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(_movePhase) * moveBobRotZ * _moveWeight);

        float fireT = Time.time * fireShakeFrequency * Mathf.PI * 2f;
        float fireShakeWeight = isFiring ? 1f : 0f;
        Vector3 fireShakePosition = new Vector3(
            Mathf.Sin(fireT) * fireShakePosX,
            Mathf.Cos(fireT * 0.7f) * fireShakePosY,
            -Mathf.Abs(Mathf.Sin(fireT * 1.2f)) * fireShakePosZ
        ) * fireShakeWeight;
        Quaternion fireShakeRotation = Quaternion.Euler(
            -Mathf.Abs(Mathf.Sin(fireT)) * fireShakeRotX * fireShakeWeight,
            0f,
            Mathf.Sin(fireT * 0.85f) * fireShakeRotZ * fireShakeWeight
        );

        transform.SetLocalPositionAndRotation(
            basePosition + moveBobPosition + fireShakePosition,
            baseRotation * moveBobRotation * fireShakeRotation
        );
    }

    private static bool IsMoveInputPressed()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return false;

        return keyboard.wKey.isPressed || keyboard.aKey.isPressed || keyboard.sKey.isPressed || keyboard.dKey.isPressed ||
               keyboard.upArrowKey.isPressed || keyboard.leftArrowKey.isPressed || keyboard.downArrowKey.isPressed || keyboard.rightArrowKey.isPressed;
    }

    private bool GetIsFiring()
    {
        if (playerCtrl != null && playerCtrl.Object != null && playerCtrl.Object.IsValid)
            return playerCtrl.IsFiring;

        var mouse = Mouse.current;
        return mouse != null && mouse.leftButton.isPressed;
    }

    private static bool GetIsAiming()
    {
        var mouse = Mouse.current;
        return mouse != null && mouse.rightButton.isPressed;
    }
}