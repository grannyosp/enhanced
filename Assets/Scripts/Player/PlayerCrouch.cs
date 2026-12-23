using UnityEngine;
using Granny2Enhanced.Input;

/// <summary>
/// Modular crouch controller for Granny 2 Enhanced (ported from Granny 3 Evolved).
/// Smoothly adjusts CharacterController height/center and camera pivot with ceiling clearance checks.
/// </summary>
public class PlayerCrouch : MonoBehaviour
{
    [Header("References")]
    public CharacterController controller;
    public Transform cameraPivot;
    public Transform upCheck;
    public CrouchHolder legacyCrouch;
    public MobileFPS legacyFps;

    [Header("Dimensions")]
    public float standHeight = 2.45f;
    public float crouchHeight = 1.1f;
    public float standPivotY = 0.65f;
    public float crouchPivotY = 0.1f;
    public float transitionSpeed = 6.0f;

    [Header("Ceiling Check")]
    public float upCheckRadius = 0.25f;
    public LayerMask obstacleMask = ~0;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip crouchClip;
    public AudioClip standClip;

    public bool IsCrouched { get; private set; }
    public bool Disabled { get; set; }

    private const float ReferenceStandHeight = 2.45f;
    private const float ReferenceCrouchHeight = 1.1f;
    private const float ReferenceCameraDrop = 1.385f;
    private const float MinCameraHeadClearance = 0.08f;

    private Vector3 _standCenter;
    private bool _capturedDimensions;
    private bool _capturedPivot;
    private float _crouchT;
    private readonly RaycastHit[] _ceilingHits = new RaycastHit[16];

    public void Initialize(CrouchHolder crouchHolder, MobileFPS fps)
    {
        legacyCrouch = crouchHolder;
        legacyFps = fps;
        if (crouchHolder != null)
        {
            controller = crouchHolder.controller != null ? crouchHolder.controller : GetComponent<CharacterController>();
            upCheck = crouchHolder.UpCheck;
            upCheckRadius = crouchHolder.RadiusSphere > 0f ? crouchHolder.RadiusSphere : 0.25f;
            if (crouchHolder.MasksCrouch.value != 0)
                obstacleMask = crouchHolder.MasksCrouch;
            audioSource = crouchHolder.Hold;
            crouchClip = crouchHolder.C;
            standClip = crouchHolder.S;
        }
        if (fps != null)
        {
            if (controller == null) controller = fps.characterController;
            cameraPivot = fps.CamPivot != null ? fps.CamPivot : fps.playerCamera;
        }
        CaptureStandingDefaults();
    }

    private void Awake()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        CaptureStandingDefaults();
    }

    private void CaptureStandingDefaults()
    {
        if (!_capturedDimensions && controller != null && controller.height > 0.5f)
        {
            standHeight = controller.height;
            _standCenter = controller.center;
            float minHeight = Mathf.Max(0.75f, controller.radius * 2f + 0.05f);
            crouchHeight = Mathf.Max(minHeight, standHeight * (ReferenceCrouchHeight / ReferenceStandHeight));
            _capturedDimensions = true;
        }

        if (!_capturedPivot && _capturedDimensions && cameraPivot != null)
        {
            standPivotY = cameraPivot.localPosition.y;
            float heightDrop = Mathf.Max(0.1f, standHeight - crouchHeight);
            float cameraDrop = heightDrop * (ReferenceCameraDrop / (ReferenceStandHeight - ReferenceCrouchHeight));
            crouchPivotY = standPivotY - cameraDrop;

            if (controller != null)
            {
                float crouchedTopLocalY = _standCenter.y + crouchHeight - standHeight * 0.5f;
                Vector3 targetLocal = cameraPivot.localPosition;
                targetLocal.y = crouchPivotY;
                Vector3 targetWorld = cameraPivot.parent != null
                    ? cameraPivot.parent.TransformPoint(targetLocal)
                    : targetLocal;
                float camInControllerY = controller.transform.InverseTransformPoint(targetWorld).y;
                float maxAllowedY = crouchedTopLocalY - MinCameraHeadClearance;
                if (camInControllerY > maxAllowedY)
                    crouchPivotY -= (camInControllerY - maxAllowedY);
            }

            _capturedPivot = true;
        }
    }

    private void Update()
    {
        if (Paused.IsPaused || Disabled)
            return;

        if (legacyCrouch != null && legacyCrouch.Disabled)
            return;

        if (legacyFps != null && !legacyFps.isAllowedToMove)
            return;

        if (legacyFps != null && legacyFps.PS != null && (legacyFps.PS.Killed || legacyFps.PS.IsJumpscared))
            return;

        if (InputAssetManager.Instance.CrouchPressed)
        {
            ToggleCrouch();
        }

        ApplyHeightAndPivotSmooth();
    }

    public void ToggleCrouch()
    {
        if (!IsCrouched)
            StartCrouch();
        else if (CanStandUp())
            StopCrouch();
    }

    public bool CanStandUp()
    {
        if (controller != null)
        {
            Vector3 scale = controller.transform.lossyScale;
            float scaleY = Mathf.Abs(scale.y) > 0.001f ? Mathf.Abs(scale.y) : 1f;
            float scaleXZ = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            if (scaleXZ < 0.001f) scaleXZ = scaleY;

            float checkRadius = Mathf.Max(0.08f, controller.radius * scaleXZ * 0.78f);
            float radiusLocalY = checkRadius / scaleY;
            float startLocalY = controller.center.y;
            float standTopLocalY = _standCenter.y + standHeight * 0.5f;
            float endLocalY = Mathf.Max(startLocalY, standTopLocalY - radiusLocalY);

            Vector3 startWorld = controller.transform.TransformPoint(new Vector3(_standCenter.x, startLocalY, _standCenter.z));
            Vector3 endWorld = controller.transform.TransformPoint(new Vector3(_standCenter.x, endLocalY, _standCenter.z));
            Vector3 delta = endWorld - startWorld;
            float dist = delta.magnitude;

            if (dist > 0.001f)
            {
                int hitCount = Physics.SphereCastNonAlloc(
                    startWorld, checkRadius, delta / dist, _ceilingHits, dist,
                    obstacleMask, QueryTriggerInteraction.Ignore);

                for (int i = 0; i < hitCount; i++)
                {
                    Collider col = _ceilingHits[i].collider;
                    if (col == null || col == controller || col.transform.IsChildOf(controller.transform))
                        continue;
                    return false;
                }
            }
            return true;
        }

        if (upCheck == null)
            return true;

        return !Physics.CheckSphere(upCheck.position, upCheckRadius, obstacleMask, QueryTriggerInteraction.Ignore);
    }

    public void StartCrouch()
    {
        if (IsCrouched) return;
        IsCrouched = true;
        SyncLegacyFlags();
        PlayClip(crouchClip);
    }

    public void StopCrouch()
    {
        if (!IsCrouched || !CanStandUp()) return;
        IsCrouched = false;
        SyncLegacyFlags();
        PlayClip(standClip);
    }

    public void ForceStandForJumpscare()
    {
        IsCrouched = false;
        _crouchT = 0f;
        SyncLegacyFlags();
        if (controller != null)
        {
            controller.height = standHeight;
            controller.center = _standCenter;
        }
        if (cameraPivot != null)
        {
            Vector3 lp = cameraPivot.localPosition;
            lp.y = standPivotY;
            cameraPivot.localPosition = lp;
        }
    }

    private void ApplyHeightAndPivotSmooth()
    {
        float heightSpan = Mathf.Max(0.1f, standHeight - crouchHeight);
        float blendRate = Mathf.Max(0.01f, transitionSpeed) / heightSpan;
        _crouchT = Mathf.MoveTowards(_crouchT, IsCrouched ? 1f : 0f, blendRate * Time.deltaTime);

        if (controller != null)
        {
            controller.height = Mathf.Lerp(standHeight, crouchHeight, _crouchT);
            float heightDelta = standHeight - controller.height;
            controller.center = new Vector3(_standCenter.x, _standCenter.y - heightDelta * 0.5f, _standCenter.z);
        }

        if (cameraPivot != null)
        {
            Vector3 lp = cameraPivot.localPosition;
            lp.y = Mathf.Lerp(standPivotY, crouchPivotY, _crouchT);
            cameraPivot.localPosition = lp;
        }
    }

    private void SyncLegacyFlags()
    {
        if (legacyCrouch != null)
        {
            legacyCrouch.IsCrouched = IsCrouched;
            legacyCrouch.isCrouching = IsCrouched;
            legacyCrouch.Starter = true;
        }
        if (legacyFps != null)
            legacyFps.IsCrouched = IsCrouched;
    }

    private void PlayClip(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
