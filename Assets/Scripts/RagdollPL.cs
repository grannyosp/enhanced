using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RagdollPL : MonoBehaviour
{
	public AudioClip[] Sounds;
	public AudioClip GrusFall;
	public AudioClip Water;
	public bool OnlyOnce;
	public float TimesDropped;
	public bool CanWater;
	public bool Stopped;
	public bool DestroyOnSound;
	public bool WaterDes;
	public bool LookCamVal;
	public GameObject CameraPlayer;
	public GameObject ManagerPL;
	public GameObject RagdollParent;
	public Vector3 ImpactDirection;
	public Rigidbody NeckRigidbody;
	public Rigidbody MainBodyRigidbody;
	public float NeckDrag;
	public float DownDrag;
	public float GrannyForce;
	public float GrandpaForce;
	public float NormalForce;
	public float HowManyBumps;
	public float MaxBumps;
	public float NeckBounceForce;
	public float BodyBounceForce;
	public Transform InitialPositionCam;
	public float CamMoveDuration;
	public Transform RagdollTransform;
	public GameObject ElectricSparkles;

		public RagdollPL()
		{
		    LookCamVal = true; ImpactDirection = Vector3.back; NeckDrag = 1.5f; DownDrag = 4;
		    GrannyForce = 2; GrandpaForce = 5; NormalForce = 3.5f; MaxBumps = 2;
		    NeckBounceForce = 3; BodyBounceForce = 2.5f; CamMoveDuration = .35f;
		}

		private AnimationClip _deathClipOverride;
		private bool _playingDeathClip;
		private GameObject _deathCamRig;
		private float _floorMinY;
		private float _deathElapsed;
		private float _extraDropY;
		private float _dropVelY;

		public void PlayDeathAnimation(AnimationClip clip, bool lockPhysics = true, Vector3? eyeWorldPos = null, Quaternion? eyeWorldYaw = null, float floorY = float.NaN)
		{
		    _deathClipOverride = clip;
		    if (clip == null || CameraPlayer == null) return;

		    _playingDeathClip = true;
		    _deathElapsed = 0f;
		    _extraDropY = 0f;
		    _dropVelY = 0f;

		    CameraPlayer.SetActive(true);
		    var ragCam = CameraPlayer.GetComponent<Camera>();
		    if (ragCam != null)
		    {
		        ragCam.enabled = true;
		        ragCam.depth = 5f;
		        if (ragCam.nearClipPlane > 0.05f) ragCam.nearClipPlane = 0.02f;
		    }

		    if (lockPhysics)
		    {
		        if (MainBodyRigidbody != null)
		        {
		            MainBodyRigidbody.isKinematic = true;
		            MainBodyRigidbody.useGravity = false;
		        }
		        if (NeckRigidbody != null)
		        {
		            NeckRigidbody.isKinematic = true;
		            NeckRigidbody.useGravity = false;
		        }
		    }

		    // Create a clean world-scale (1,1,1) rig so PlayerDie / PlayerDie2 / PlayerEaten curves
		    // execute at their true authored amplitude and direction (not scaled by Body=100 * head=0.016 * P_R_D=(0.468,0.468,0.805)).
		    if (_deathCamRig == null)
		    {
		        _deathCamRig = new GameObject("DeathCamRig_Temp");
		        _deathCamRig.transform.localScale = Vector3.one;
		    }

		    Vector3 eyePos = eyeWorldPos ?? (transform.position + Vector3.up * 1.4f);
		    // PlayerDie / PlayerDie2 start at local y = +0.1417, so offset rig down so t=0 matches the exact eye height.
		    float startOffsetY = (clip.name == "PlayerDie" || clip.name == "PlayerDie2") ? 0.14f : 0f;
		    Vector3 rigPos = eyePos - Vector3.up * startOffsetY;
		    Quaternion rigRot = eyeWorldYaw ?? Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
		    _deathCamRig.transform.SetPositionAndRotation(rigPos, rigRot);

		    // Rest camera right on the floor surface (0.08m above floor avoids near-clip slicing while visibly touching the ground).
		    const float camGroundClearance = 0.08f;
		    if (!float.IsNaN(floorY))
		    {
		        _floorMinY = floorY + camGroundClearance;
		    }
		    else
		    {
		        RaycastHit[] hits = Physics.RaycastAll(eyePos + Vector3.up * 0.1f, Vector3.down, 8f, ~0, QueryTriggerInteraction.Ignore);
		        float bestY = float.NegativeInfinity;
		        for (int i = 0; i < hits.Length; i++)
		        {
		            var h = hits[i];
		            if (h.collider == null || h.collider is CharacterController) continue;
		            if (h.collider.transform.GetComponentInParent<RagdollPL>() != null) continue;
		            if (h.collider.transform.GetComponentInParent<AI_Granny>() != null) continue;
		            if (h.collider.transform.GetComponentInParent<AI_Grandpa>() != null) continue;
		            if (h.normal.y < 0.55f || h.point.y > eyePos.y - 0.5f) continue;
		            if (h.point.y > bestY) bestY = h.point.y;
		        }
		        _floorMinY = (!float.IsNegativeInfinity(bestY) ? bestY : (eyePos.y - 1.65f)) + camGroundClearance;
		    }

		    CameraPlayer.transform.SetParent(_deathCamRig.transform, false);
		    CameraPlayer.transform.localPosition = Vector3.zero;
		    CameraPlayer.transform.localRotation = Quaternion.identity;
		    CameraPlayer.transform.localScale = Vector3.one;

		    var anim = CameraPlayer.GetComponent<Animation>();
		    if (anim == null) anim = CameraPlayer.AddComponent<Animation>();
		    anim.enabled = true;
		    if (anim.GetClip(clip.name) == null)
		        anim.AddClip(clip, clip.name);
		    anim.Stop();
		    var st = anim[clip.name];
		    if (st != null)
		    {
		        st.wrapMode = WrapMode.ClampForever;
		        st.speed = 1f;
		        st.time = 0f;
		    }
		    anim.Play(clip.name);
		    anim.Sample();
		}

		private void LateUpdate()
		{
		    if (!_playingDeathClip || CameraPlayer == null) return;
		    _deathElapsed += Time.deltaTime;

		    Vector3 p = CameraPlayer.transform.position;
		    float animatedY = p.y;

		    // Ensure the camera always finishes touching the floor even on tall ledges or alternate clips.
		    if (_deathElapsed > 0.85f && animatedY - _extraDropY > _floorMinY + 0.01f)
		    {
		        _dropVelY += 18f * Time.deltaTime;
		        _extraDropY += _dropVelY * Time.deltaTime;
		        float maxDrop = animatedY - _floorMinY;
		        if (_extraDropY >= maxDrop)
		        {
		            _extraDropY = maxDrop;
		            _dropVelY = 0f;
		        }
		    }

		    p.y = animatedY - _extraDropY;
		    if (p.y < _floorMinY)
		        p.y = _floorMinY;

		    CameraPlayer.transform.position = p;
		}

		private void OnDestroy()
		{
		    if (_deathCamRig != null)
		        Destroy(_deathCamRig);
		}

		private void Start()
		{
		    ManagerPL = GameObject.Find("PlayerManage");
		    StartCoroutine(DestroyTimer());

		    PlayerStatus status = ManagerPL != null ? ManagerPL.GetComponent<PlayerStatus>() : null;
		    bool hitByGranny = status != null && status.LookAtGranny;
		    bool hitByGrandpa = status != null && status.LookAtGrandpa;

		    // Ensure the ragdoll camera renders immediately when Player is disabled.
		    if (CameraPlayer != null)
		    {
		        CameraPlayer.SetActive(true);
		        var ragCam = CameraPlayer.GetComponent<Camera>();
		        if (ragCam != null) ragCam.enabled = true;
		    }

		    // Orient ragdoll toward the enemy that hit us so the fall/knockback aligns with the attacker.
		    GameObject enemyHead = null;
		    if (hitByGranny) enemyHead = GameObject.Find("GrannyHeadPos");
		    else if (hitByGrandpa) enemyHead = GameObject.Find("GranpaHeadPos");
		    if (enemyHead != null)
		        LookAt(enemyHead.transform);

		    // If an enemy-specific death animation clip was already assigned (PlayerDie / PlayerDie2 / PlayerEaten / playerElectric),
		    // let that clip drive the camera cleanly to the ground without physics pulling it through trigger colliders.
		    if (_playingDeathClip && _deathClipOverride != null)
		        return;

		    // Fallback physics ragdoll impulse when no legacy clip is available.
		    Vector3 knockDir = transform.forward * -1f;
		    if (enemyHead != null && RagdollParent != null)
		    {
		        Vector3 away = RagdollParent.transform.position - enemyHead.transform.position;
		        away.y = 0f;
		        if (away.sqrMagnitude > 0.0001f)
		            knockDir = away.normalized;
		    }
		    else if (ImpactDirection.sqrMagnitude > 0.0001f)
		    {
		        knockDir = transform.TransformDirection(-ImpactDirection.normalized);
		    }

		    float force = hitByGrandpa ? GrandpaForce : hitByGranny ? GrannyForce : NormalForce;
		    if (force < 3.5f) force = 3.5f;

		    if (MainBodyRigidbody != null)
		    {
		        MainBodyRigidbody.isKinematic = false;
		        MainBodyRigidbody.useGravity = true;
		        MainBodyRigidbody.WakeUp();
		        MainBodyRigidbody.AddForce(knockDir * (force * 0.8f) + Vector3.down * (DownDrag * 0.5f), ForceMode.Impulse);
		        Vector3 bodySpin = Vector3.Cross(Vector3.up, knockDir) * (force * 0.45f)
		            + new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-0.8f, 0.8f), UnityEngine.Random.Range(-1f, 1f)) * (force * 0.25f);
		        MainBodyRigidbody.AddTorque(bodySpin, ForceMode.Impulse);
		    }

		    if (NeckRigidbody != null)
		    {
		        NeckRigidbody.isKinematic = false;
		        NeckRigidbody.useGravity = true;
		        NeckRigidbody.WakeUp();
		        NeckRigidbody.AddForce(knockDir * (force * NeckDrag) + Vector3.down * DownDrag, ForceMode.Impulse);
		        Vector3 headSpin = Vector3.Cross(Vector3.up, knockDir) * (force * 0.9f)
		            + new Vector3(UnityEngine.Random.Range(-1.2f, 1.2f), UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1.2f, 1.2f)) * (force * 0.35f);
		        NeckRigidbody.AddTorque(headSpin, ForceMode.Impulse);
		    }
		}

		public void LookAt(Transform target)
		{
		    if (!target || !RagdollParent) return;
		    Vector3 direction = target.position - RagdollParent.transform.position; direction.y = 0;
		    if (direction.sqrMagnitude > .000001f) RagdollParent.transform.rotation = Quaternion.LookRotation(direction);
		}

		private void Update()
		{
		    if (ManagerPL == null) ManagerPL = GameObject.Find("PlayerManage");
		}
		// Enhanced: floor ("golv"), gravel ("grass", GrusFall sound) and noisy surfaces ("Noice").
		private void OnTriggerEnter(Collider other)
		{
		    string tag = other.gameObject.tag;
		    if (tag == "water")
		    {
		        if (!WaterDes) return;
		        gameObject.AddComponent<DestroyTimer>();
		        GetComponent<DestroyTimer>().TimeW = 15;
		        return;
		    }
		    bool floor = tag == "golv", grass = tag == "grass", noisy = tag == "Noice";
		    if (!floor && !grass && !noisy) return;
		    if (Stopped) return;
		    if (!OnlyOnce)
		    {
		        if (DestroyOnSound) gameObject.AddComponent<DestroyTimer>();
		        if (grass) GetComponent<AudioSource>().PlayOneShot(GrusFall);
		        else PlayRandomSound();
		        ImpactBodyFloor();
		        return;
		    }
		    if (TimesDropped != 0) return;
		    if (grass) GetComponent<AudioSource>().PlayOneShot(GrusFall);
		    else PlayRandomSound();
		    if (DestroyOnSound)
		    {
		        gameObject.AddComponent<DestroyTimer>();
		        if (noisy) GetComponent<DestroyTimer>().TimeW = 15;
		    }
		    if (transform.parent) transform.parent.gameObject.layer = LayerMask.NameToLayer("Door");
		}
		private IEnumerator DestroyTimer()
		{
		    yield return new WaitForSeconds(.1f); LookCamVal = false;
		    yield return new WaitForSeconds(7);
		    if (RagdollParent) Destroy(RagdollParent);
		}
		public void PlayRandomSound()
		{
		    var sound = GetComponent<AudioSource>();
		    if (sound && Sounds != null && Sounds.Length > 0) sound.PlayOneShot(Sounds[UnityEngine.Random.Range(0, Sounds.Length)]);
		}
		public void ImpactBodyFloor()
		{
		    if (HowManyBumps >= MaxBumps || !NeckRigidbody) return;
		    NeckRigidbody.isKinematic = false; NeckRigidbody.linearVelocity = NeckRigidbody.angularVelocity = Vector3.zero;
		    Vector3 forward = RagdollParent ? RagdollParent.transform.forward : transform.forward;
		    NeckRigidbody.AddForce((forward * .2f + Vector3.up * .4f).normalized * NeckBounceForce, ForceMode.Impulse);
		    Vector3 random = new Vector3(UnityEngine.Random.Range(-1.5f, 1.5f), UnityEngine.Random.Range(-.5f, .5f), UnityEngine.Random.Range(-1.5f, 1.5f));
		    NeckRigidbody.AddTorque(random * NeckBounceForce * .5f, ForceMode.Impulse);
		    NeckRigidbody.AddTorque(Vector3.Cross(forward, Vector3.up) * NeckBounceForce * .75f, ForceMode.Impulse);
		    HowManyBumps++;
		}
		private IEnumerator MoveCamToInitial()
		{
		    Vector3 start = CameraPlayer.transform.position;
		    for (float t = 0; t < CamMoveDuration;)
		    {
		        t += Time.deltaTime;
		        if (!CameraPlayer || !InitialPositionCam) yield break;
		        CameraPlayer.transform.position = Vector3.Lerp(start, InitialPositionCam.position, t / CamMoveDuration);
		        yield return null;
		    }
		    if (CameraPlayer && InitialPositionCam) CameraPlayer.transform.position = InitialPositionCam.position;
		}
}
