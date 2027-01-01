using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ImpactBodies : MonoBehaviour
{
	public float RadiusImpact;
	public float PushImpact;

	public ImpactBodies()
	{
		RadiusImpact = 20f;
		PushImpact = 15f;
	}

	private void Start()
	{
		foreach (Collider hit in Physics.OverlapSphere(transform.position, RadiusImpact))
		{
			Rigidbody body = hit.GetComponent<Rigidbody>();
			if (body != null)
			{
				Vector3 direction = (hit.transform.position - transform.position).normalized;
				body.AddForce(direction * PushImpact, ForceMode.Impulse);
			}
		}
	}
}
