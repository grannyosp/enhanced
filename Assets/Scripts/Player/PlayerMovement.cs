using UnityEngine;
using Granny2Enhanced.Input;

/// <summary>
/// Modular first-person movement controller for Granny 2 Enhanced (ported from Granny 3 Evolved).
/// Driven exclusively by InputAssetManager (New Input System + UI Toolkit touch feed).
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("Core References")]
    public CharacterController controller;
    public MobileFPS legacyFps;
    public PlayerCrouch playerCrouch;
    public FootStep footStep;
    public FallingHolder fallingHolder;

    [Header("Movement Settings")]
    public float walkSpeed = 6.0f;
    public float crouchSpeed = 2.8f;
    public float webWalkSpeed = 1.0f;
    public float webCrouchSpeed = 0.3f;
    public float gravity = 20.0f;
    public float maxFallSpeed = 45.0f;
    public float smoothAccelRate = 12.0f;
    public float smoothDecelRate = 14.0f;
    public float stepDownSnapDistance = 0.45f;

    [Header("Footsteps")]
    public float walkStepInterval = 0.46f;
    public float crouchStepInterval = 0.68f;

    [Header("Runtime State")]
    public bool isMoving;
    public bool isGrounded;

    private Vector3 _horizontalVelocity;
    private float _verticalVelocity;
    private float _stepTimer;
    private float _ungroundedTimer;
    private Transform _activePlatform;
    private Vector3 _lastPlatformPosition;
    private readonly RaycastHit[] _groundHits = new RaycastHit[8];

    public void Initialize(MobileFPS fps, PlayerCrouch crouch)
    {
        legacyFps = fps;
        playerCrouch = crouch;
        if (fps != null)
        {
            controller = fps.characterController;
            walkSpeed = fps.SpeedMove > 0f ? fps.SpeedMove : 6.0f;
            crouchSpeed = fps.SpeedMoveCrouch > 0f && fps.SpeedMoveCrouch < walkSpeed ? fps.SpeedMoveCrouch : 2.8f;
            gravity = fps.FallSpeed > 0f ? Mathf.Max(fps.FallSpeed, 9.81f) : 20.0f;
            fallingHolder = fps.FallingHolder;
            if (footStep == null)
                footStep = fps.GetComponentInChildren<FootStep>();
        }
    }

    private void Awake()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        if (footStep == null) footStep = GetComponentInChildren<FootStep>();
        if (fallingHolder == null) fallingHolder = GetComponent<FallingHolder>();
    }

    private void Update()
    {
        if (controller == null || !controller.enabled || Paused.IsPaused)
            return;

        if (legacyFps != null && legacyFps.PS != null && (legacyFps.PS.Killed || legacyFps.PS.IsJumpscared))
            return;

        if (Ladder_Trigger.IsAnyClimbing)
        {
            ResetVelocity();
            _ungroundedTimer = 0f;
            return;
        }

        ApplyPlatformDelta();

        isGrounded = CheckGrounded();
        _ungroundedTimer = isGrounded ? 0f : (_ungroundedTimer + Time.deltaTime);
        bool allowed = CanMove();

        float targetSpeed = GetCurrentTargetSpeed();
        Vector3 inputDir = allowed ? ReadMoveInput() : Vector3.zero;
        Vector3 desiredHorizontal = inputDir * targetSpeed;

        bool smoothMovement = GameSettingsKeys.GetBool(GameSettingsKeys.SmoothMovement, true);
        if (smoothMovement)
        {
            float rate = inputDir.sqrMagnitude > 0.01f ? smoothAccelRate : smoothDecelRate;
            _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, desiredHorizontal, rate * Mathf.Max(targetSpeed, 1f) * Time.deltaTime);
        }
        else
        {
            _horizontalVelocity = desiredHorizontal;
        }

        bool wasGrounded = isGrounded;
        bool inElev = legacyFps != null && legacyFps.InElev;
        bool isFallingHeld = fallingHolder != null && fallingHolder.isFalling;

        if (inElev)
        {
            _verticalVelocity = 0f;
        }
        else if (isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }
        else
        {
            _verticalVelocity -= gravity * Time.deltaTime;
            _verticalVelocity = Mathf.Max(_verticalVelocity, -Mathf.Max(1f, maxFallSpeed));
        }

        Vector3 motion = _horizontalVelocity + Vector3.up * _verticalVelocity;
        controller.Move(motion * Time.deltaTime);

        // Snap cleanly down stairs/slopes so descending steps doesn't briefly unground and stall each frame.
        if (wasGrounded && !inElev && !isFallingHeld && !controller.isGrounded && _horizontalVelocity.sqrMagnitude > 0.01f)
        {
            if (TrySnapDownToGround())
            {
                isGrounded = true;
                _ungroundedTimer = 0f;
                _verticalVelocity = -2f;
            }
        }
        else
        {
            isGrounded = CheckGrounded();
            if (isGrounded) _ungroundedTimer = 0f;
        }

        isMoving = allowed && _horizontalVelocity.sqrMagnitude > 0.12f;
        if (legacyFps != null)
        {
            legacyFps.isMoving = isMoving;
            legacyFps.moveSpeed = targetSpeed;
        }

        UpdateFootsteps();
    }

    private bool CanMove()
    {
        // Ignore single-frame step-edge unground flickers; only block movement during real air falls or landing.
        if (fallingHolder != null && (fallingHolder.isLanding || (fallingHolder.isFalling && _ungroundedTimer > 0.18f)))
            return false;

        if (legacyFps != null)
        {
            if (!legacyFps.isAllowedToMove || !legacyFps.AbleToMove)
                return false;
            if (legacyFps.SystemDay != null && legacyFps.SystemDay.PlayerBedAnim != null &&
                legacyFps.SystemDay.PlayerBedAnim.transform.parent != null &&
                legacyFps.SystemDay.PlayerBedAnim.transform.parent.gameObject.activeSelf)
                return false;
            if (legacyFps.PS != null && (legacyFps.PS.InBed1 || legacyFps.PS.InBed2 || legacyFps.PS.InBed3 || legacyFps.PS.InBed4 || legacyFps.PS.InBed5))
                return false;
        }
        return true;
    }

    private float GetCurrentTargetSpeed()
    {
        bool crouched = (playerCrouch != null && playerCrouch.IsCrouched) || (legacyFps != null && legacyFps.IsCrouched);
        bool inWeb = legacyFps != null && legacyFps.InWeb;
        if (inWeb)
            return crouched ? webCrouchSpeed : webWalkSpeed;
        return crouched ? crouchSpeed : walkSpeed;
    }

    private Vector3 ReadMoveInput()
    {
        Vector2 move = InputAssetManager.Instance.MoveInput;
        Vector3 dir = transform.right * move.x + transform.forward * move.y;
        if (dir.sqrMagnitude > 1f)
            dir.Normalize();
        return dir;
    }

    private bool CheckGrounded()
    {
        if (controller.isGrounded)
            return true;

        if (_verticalVelocity > 0.1f)
            return false;

        Vector3 lossy = transform.lossyScale;
        float scaleY = Mathf.Max(0.1f, Mathf.Abs(lossy.y));
        float scaleXZ = Mathf.Max(0.1f, Mathf.Max(Mathf.Abs(lossy.x), Mathf.Abs(lossy.z)));
        float radius = Mathf.Clamp(controller.radius * scaleXZ * 0.85f, 0.08f, 0.45f);
        float halfHeight = Mathf.Max(radius, controller.height * 0.5f * scaleY);
        Vector3 worldCenter = transform.TransformPoint(controller.center);
        Vector3 feet = worldCenter - Vector3.up * Mathf.Max(0f, halfHeight - radius);
        Vector3 origin = feet + Vector3.up * 0.03f;
        float castDistance = 0.08f + controller.skinWidth;
        LayerMask mask = legacyFps != null && legacyFps.groundLayerMask.value != 0
            ? legacyFps.groundLayerMask
            : (LayerMask)~0;

        int hitCount = Physics.SphereCastNonAlloc(origin, radius, Vector3.down, _groundHits, castDistance, mask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = _groundHits[i].collider;
            if (hit == null || hit == controller) continue;
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            if (_groundHits[i].normal.y > 0.45f) return true;
        }
        return false;
    }

    private bool TrySnapDownToGround()
    {
        if (stepDownSnapDistance <= 0.01f)
            return false;

        Vector3 lossy = transform.lossyScale;
        float scaleY = Mathf.Max(0.1f, Mathf.Abs(lossy.y));
        float halfHeight = Mathf.Max(0.1f, controller.height * 0.5f * scaleY);
        Vector3 worldCenter = transform.TransformPoint(controller.center);
        Vector3 feet = worldCenter - Vector3.up * halfHeight;
        float startOffset = Mathf.Max(0.12f, controller.skinWidth + 0.08f);
        float maxDrop = stepDownSnapDistance * Mathf.Max(1f, scaleY);
        Vector3 origin = feet + Vector3.up * startOffset;
        float maxDist = startOffset + controller.skinWidth + maxDrop;
        LayerMask mask = legacyFps != null && legacyFps.groundLayerMask.value != 0
            ? legacyFps.groundLayerMask
            : (LayerMask)~0;

        int hitCount = Physics.RaycastNonAlloc(origin, Vector3.down, _groundHits, maxDist, mask, QueryTriggerInteraction.Ignore);
        float bestDropAboveSkin = float.MaxValue;
        bool found = false;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = _groundHits[i].collider;
            if (hit == null || hit == controller) continue;
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            if (_groundHits[i].normal.y < 0.45f) continue;

            // CharacterController hovers at skinWidth above ground; subtract it so we don't slam into ramps/steps.
            float dropAboveSkin = (_groundHits[i].distance - startOffset) - controller.skinWidth;
            if (dropAboveSkin >= -0.02f && dropAboveSkin <= maxDrop && dropAboveSkin < bestDropAboveSkin)
            {
                bestDropAboveSkin = dropAboveSkin;
                found = true;
            }
        }

        if (!found)
            return false;

        float moveDown = Mathf.Max(0f, bestDropAboveSkin) + 0.005f;
        controller.Move(Vector3.down * moveDown);
        return true;
    }

    private void ApplyPlatformDelta()
    {
        if (legacyFps != null && legacyFps.InElev && legacyFps.ElevatorObj != null)
        {
            Transform plat = legacyFps.ElevatorObj.transform;
            if (_activePlatform != plat)
            {
                _activePlatform = plat;
                _lastPlatformPosition = plat.position;
            }
            else
            {
                Vector3 delta = plat.position - _lastPlatformPosition;
                if (delta.sqrMagnitude > 0f)
                    controller.Move(delta);
                _lastPlatformPosition = plat.position;
            }
        }
        else
        {
            _activePlatform = null;
        }
    }

    private void UpdateFootsteps()
    {
        if (!isMoving || !isGrounded || footStep == null)
        {
            _stepTimer = 0.08f;
            return;
        }

        bool crouched = (playerCrouch != null && playerCrouch.IsCrouched) || (legacyFps != null && legacyFps.IsCrouched);
        float interval = crouched ? crouchStepInterval : walkStepInterval;
        _stepTimer -= Time.deltaTime;
        if (_stepTimer <= 0f)
        {
            footStep.PlaySound();
            _stepTimer = interval;
        }
    }

    public void ResetVelocity()
    {
        _horizontalVelocity = Vector3.zero;
        _verticalVelocity = 0f;
        isMoving = false;
    }
}
