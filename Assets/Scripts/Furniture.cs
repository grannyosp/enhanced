using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Furniture : MonoBehaviour
{
	public FurnitureUnit[] FurnitureUnits;

		public void CleanUp()
		{
			foreach (var unit in FurnitureUnits) unit.CleanUpFurniture();
		}
}
