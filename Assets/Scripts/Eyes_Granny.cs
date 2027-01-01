using UnityEngine;

public class Eyes_Granny : MonoBehaviour
{
	public Camera CameraView;
	public float ViewRange;
	public GameObject Player;
	public bool IsChasing;
	public bool Seeing;
	public float TimerStopVision;
	public float MaxVisionConvinced;
	public float SquareMagnitude;
	public PlayerStatus PlayerStatus;
	public AI_Granny AI;
	public bool PlayerSpotted;
	public AudioSource SeeS;
	public Escapes E;

	public Eyes_Granny() { ViewRange = 100f; MaxVisionConvinced = 4f; }

	internal static void DifficultyVision(PlayerStatus status, ref float viewRange, ref float maxConvinced)
	{
		bool under = status != null && status.HidingUnderThings;
		switch (PlayerPrefs.GetInt(GameSettingsKeys.Difficulty, 1))
		{
			case 0: viewRange = 500f; maxConvinced = under ? 3f : 6f; break;
			case 1: viewRange = 900f; maxConvinced = under ? 4f : 8f; break;
			case 2: viewRange = 1200f; maxConvinced = under ? 5f : 10f; break;
			case 3: viewRange = 1500f; maxConvinced = under ? 5.5f : 12f; break;
			case 4: viewRange = 1500f; maxConvinced = under ? 6f : 16f; break;
		}
	}

	internal static bool InView(Camera cam, Vector3 player)
	{
		if (cam == null) return false;
		Vector3 v = cam.WorldToViewportPoint(player);
		return v.z > 0f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f;
	}

	internal static bool InFallbackFov(Transform eye, Vector3 targetPos, float halfAngleDeg)
	{
		Vector3 toTarget = targetPos - eye.position;
		if (toTarget.sqrMagnitude < 0.001f) return true;
		return Vector3.Angle(eye.forward, toTarget.normalized) <= halfAngleDeg;
	}

	private void FixedUpdate()
	{
		if (Paused.IsPaused || AI == null || Player == null) return;
		if (AI.PlayerStatus != null && AI.PlayerStatus.Killed) return;
		if (AI.IsDying)
		{
			Seeing = false;
			return;
		}

		DifficultyVision(AI.PlayerStatus, ref ViewRange, ref MaxVisionConvinced);
		Vector3 playerPos = Player.transform.position;
		SquareMagnitude = (playerPos - transform.position).sqrMagnitude;
		bool inView = CameraView != null ? InView(CameraView, playerPos) : InFallbackFov(transform, playerPos, 65f);

		if (SquareMagnitude < ViewRange && inView &&
			Physics.Linecast(transform.position, playerPos, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore) &&
			hit.collider != null && hit.collider.CompareTag("Player"))
		{
			Seeing = true;
			PlayerSpotted = true;
			AI.UnSeenPlayer = false;
			TimerStopVision = 0f;

			if (!IsChasing || !AI.IsChasing)
			{
				AI.IsChasing = true;
				AI.ChaseAction();
				bool allyChasing = AI.Ally != null && AI.Ally.gameObject.activeSelf && AI.Ally.IsChasing;
				if (!allyChasing && SeeS != null && PlayerPrefs.GetInt("Chase") == 3)
					SeeS.Play();
				if (AI.ScreenEffects != null) AI.ScreenEffects.NormalSee = true;
			}
			IsChasing = true;
		}
		else
		{
			Seeing = false;
		}

		if (AI.IsChasing && !AI.IsAngry)
		{
			if (!Seeing)
			{
				TimerStopVision += Time.fixedDeltaTime;
				if (TimerStopVision < MaxVisionConvinced) return;
				TimerStopVision = 0f;
				PlayerSpotted = false;
				AI.UnSeenPlayer = true;
				AI.StopChase();
				IsChasing = false;
				bool allyChasing = AI.Ally != null && AI.Ally.gameObject.activeSelf && AI.Ally.EnemyVision != null && AI.Ally.EnemyVision.IsChasing;
				if (!allyChasing && AI.ScreenEffects != null)
					AI.ScreenEffects.NormalSee = false;
			}
			else
			{
				AI.UnSeenPlayer = false;
				PlayerSpotted = true;
				TimerStopVision = 0f;
			}
		}
	}
}
