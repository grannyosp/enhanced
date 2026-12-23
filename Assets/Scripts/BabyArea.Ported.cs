using UnityEngine;

// Ported from Annotated-Pseudocode/BabyArea.c (Granny 2 Enhanced, IL2CPP x64).
// Added zone bounds helpers so AI_Baby stays strictly inside its designated area.
public partial class BabyArea
{
	private BoxCollider _zoneCollider;

	private void Awake()
	{
		_zoneCollider = GetComponent<BoxCollider>();
	}

	private BoxCollider ZoneCollider
	{
		get
		{
			if (_zoneCollider == null) _zoneCollider = GetComponent<BoxCollider>();
			return _zoneCollider;
		}
	}

	public bool ContainsXZ(Vector3 worldPos, float margin = 0f, float yPadding = 2.5f)
	{
		BoxCollider col = ZoneCollider;
		if (col == null) return true;

		Vector3 local = transform.InverseTransformPoint(worldPos) - col.center;
		Vector3 half = col.size * 0.5f;
		Vector3 lossy = transform.lossyScale;

		float marginX = Mathf.Abs(lossy.x) > 0.0001f ? margin / Mathf.Abs(lossy.x) : 0f;
		float marginZ = Mathf.Abs(lossy.z) > 0.0001f ? margin / Mathf.Abs(lossy.z) : 0f;
		float padY = Mathf.Abs(lossy.y) > 0.0001f ? yPadding / Mathf.Abs(lossy.y) : 0f;

		return Mathf.Abs(local.x) <= Mathf.Max(0f, half.x - marginX)
			&& Mathf.Abs(local.z) <= Mathf.Max(0f, half.z - marginZ)
			&& Mathf.Abs(local.y) <= half.y + padY;
	}

	public Vector3 ClampToZone(Vector3 worldPos, float margin = 0.5f)
	{
		BoxCollider col = ZoneCollider;
		if (col == null) return worldPos;

		Vector3 local = transform.InverseTransformPoint(worldPos) - col.center;
		Vector3 half = col.size * 0.5f;
		Vector3 lossy = transform.lossyScale;

		float maxX = Mathf.Max(0f, half.x - (Mathf.Abs(lossy.x) > 0.0001f ? margin / Mathf.Abs(lossy.x) : 0f));
		float maxZ = Mathf.Max(0f, half.z - (Mathf.Abs(lossy.z) > 0.0001f ? margin / Mathf.Abs(lossy.z) : 0f));

		local.x = Mathf.Clamp(local.x, -maxX, maxX);
		local.z = Mathf.Clamp(local.z, -maxZ, maxZ);

		Vector3 clamped = transform.TransformPoint(local + col.center);
		clamped.y = worldPos.y;
		return clamped;
	}

	private void Update()
	{
		if (Player == null || !Player.activeSelf || (PS != null && PS.Killed))
		{
			PlayerPresent = false;
			return;
		}
		if (PlayerPresent && !ContainsXZ(Player.transform.position))
			PlayerPresent = false;
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player") PlayerPresent = true;
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player") PlayerPresent = false;
	}
}
