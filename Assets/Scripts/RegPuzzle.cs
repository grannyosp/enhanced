using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RegPuzzle : MonoBehaviour
{
	[Header("Core")]
	public GameObject requiredItem;
	public bool moreThanOne;
	public string failedText;
	public bool isTimed;
	public float timerEventTimed;
	public bool performedAction;
	[Header("Actions")]
	public UnityEvent performedEvent;
	public UnityEvent timedEvent;
	public UnityEvent performedEventNo;

		public void Interacted()
		{
			if (performedAction) return;
			if (!requiredItem.activeSelf) { performedEventNo.Invoke(); return; }
			performedAction = true;
			performedEvent.Invoke();
			if (isTimed) StartCoroutine(InitiateTimedEvent());
		}
		public IEnumerator InitiateTimedEvent()
		{
			yield return new WaitForSeconds(timerEventTimed);
			timedEvent.Invoke();
		}
}
