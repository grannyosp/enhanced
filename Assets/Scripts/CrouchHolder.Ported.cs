using UnityEngine;

// Compatibility bridge for Granny 2 Enhanced.
// Preserves all serialized fields in CrouchHolder.cs while delegating crouch state/input to PlayerCrouch.
public partial class CrouchHolder
{
	private PlayerCrouch _playerCrouch;

	public CrouchHolder()
	{
		Starter = true;
		RadiusSphere = .5f;
		RadiusSphere2 = .5f;
		RadiusSphere3 = 2f;
	}

	private void Start()
	{
		if (controller != null)
		{
			originalCenter = controller.center;
			originalHeight = controller.height;
		}
		EnsurePlayerCrouch();
	}

	private PlayerCrouch EnsurePlayerCrouch()
	{
		if (_playerCrouch == null)
		{
			_playerCrouch = GetComponent<PlayerCrouch>();
			if (_playerCrouch == null) _playerCrouch = gameObject.AddComponent<PlayerCrouch>();
			_playerCrouch.Initialize(this, FPS2 != null ? FPS2 : GetComponent<MobileFPS>());
		}
		return _playerCrouch;
	}

	public void ToggleCrouch()
	{
		if ((HolderF != null && (HolderF.isLanding || HolderF.isFalling)) || Disabled || Paused.IsPaused)
			return;
		var pc = EnsurePlayerCrouch();
		pc.Disabled = Disabled;
		pc.ToggleCrouch();
	}

	private void Update()
	{
		// Keep footstep floor detection active; crouch input and smooth transitions live in PlayerCrouch.
		if (checkGround != null && StepsHold != null)
		{
			if (Physics.Raycast(checkGround.transform.position, Vector3.down, out RaycastHit hit, 1f))
			{
				UnityEngine.Debug.DrawRay(checkGround.transform.position, Vector3.down * hit.distance, Color.green);
				if (hit.collider.CompareTag("golv") || hit.collider.CompareTag("Noice")) WhichFloor(false, true, false);
				else if (hit.collider.CompareTag("water")) WhichFloor(false, false, true);
				else if (hit.collider.CompareTag("grass")) WhichFloor(true, false, false);
			}
		}

		if (_playerCrouch != null)
		{
			IsCrouched = _playerCrouch.IsCrouched;
			isCrouching = _playerCrouch.IsCrouched;
			Starter = true;
		}
	}

	public bool CanStandUp()
	{
		return EnsurePlayerCrouch().CanStandUp();
	}

	public void WhichFloor(bool outside, bool house, bool water)
	{
		if (StepsHold == null) return;
		StepsHold.Outside = outside;
		StepsHold.House = house;
		StepsHold.Water = water;
	}

	public void StartCrouch()
	{
		EnsurePlayerCrouch().StartCrouch();
	}

	public void StopCrouch()
	{
		EnsurePlayerCrouch().StopCrouch();
	}

	public void ResetToStanding()
	{
		EnsurePlayerCrouch().ForceStandForJumpscare();
	}

	public void CrouchStopJumpscare()
	{
		EnsurePlayerCrouch().ForceStandForJumpscare();
	}
}
