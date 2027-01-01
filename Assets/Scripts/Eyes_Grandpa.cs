using UnityEngine;

public class Eyes_Grandpa : MonoBehaviour
{
	public Camera CameraView;
	public float ViewRange;
	public GameObject Player;
	public bool IsChasing;
	public bool Seeing;
	public float TimerStopVision;
	public float MaxVisionConvinced;
	public AudioSource Talk;
	public AudioClip[] YappingClips;
	public float SquareMagnitude;
	public PlayerStatus PlayerStatus;
	public AI_Grandpa AI;
	public bool PlayerSpotted;
	public GameObject NoiseObjGranny;
	public AudioSource SeeS;
	public Escapes E;
	public float OriginalGrandpaPitch;

	private void FixedUpdate()
	{
		if (Paused.IsPaused || AI == null || Player == null) return;
		if (AI.PlayerStatus != null && AI.PlayerStatus.Killed) return;

		Eyes_Granny.DifficultyVision(AI.PlayerStatus, ref ViewRange, ref MaxVisionConvinced);

		if (Talk != null)
		{
			if (!AI.IsDying)
			{
				Talk.pitch = OriginalGrandpaPitch;
				Talk.volume = .25f;
			}
			else
			{
				Talk.pitch = Mathf.Max(0f, Talk.pitch - Time.fixedDeltaTime * .2f);
				Talk.volume = Mathf.Max(0f, Talk.volume - Time.fixedDeltaTime * .25f);
			}
		}

		if (AI.IsDying)
		{
			Seeing = false;
			return;
		}

		Vector3 playerPos = Player.transform.position;
		SquareMagnitude = (playerPos - transform.position).sqrMagnitude;
		bool inView = CameraView != null ? Eyes_Granny.InView(CameraView, playerPos) : Eyes_Granny.InFallbackFov(transform, playerPos, 68f);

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
				if (!AI.IsDying)
				{
					if (NoiseObjGranny != null)
					{
						var noise = Instantiate(NoiseObjGranny, AI.transform.position, AI.transform.rotation);
						if (noise != null && !noise.activeSelf) noise.SetActive(true);
					}
					if (Talk != null && YappingClips != null && YappingClips.Length > 0)
					{
						var clip = YappingClips[Random.Range(0, YappingClips.Length)];
						if (clip != null) Talk.PlayOneShot(clip);
					}
				}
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
