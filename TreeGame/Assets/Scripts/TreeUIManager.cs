using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeUIManager : MonoBehaviour {
	[SerializeField] TreeScript treeScript;
	[SerializeField] Rotate rotateScript;
	[SerializeField] CameraScript cameraScript;
	[SerializeField] ColorControllerUI leafColor;
	[SerializeField] ColorControllerUI branchColor;

	void Start() {
		//leafColor  .SetColor (treeScript.colorGradient.colorKeys [2].color);
		//branchColor.SetColor (treeScript.colorGradient.colorKeys [0].color);
	}

	public void SetWidth(float percentage) {
		treeScript.width = GetPercentageOfTheWay (percentage, 0.5f, 4);
		treeScript.Generate ();
	}

	public void SetHeight(float percentage) {
		treeScript.height = GetPercentageOfTheWay (percentage, 1, 6);
		treeScript.Generate ();
	}

	public void SetSides(float percentage) {
		treeScript.sides = (int)GetPercentageOfTheWay (percentage, 4, 8);
		treeScript.Generate ();
	}

	public void SetRotationSpeed(float percentage) {
		rotateScript.speed = GetPercentageOfTheWay (percentage, 0, 80);
	}

	public void SetZoomAmount(float percentage) {
		cameraScript.percentage = percentage;
	}

	public void SetLeafColor() {
		GradientColorKey[] gCKeys = treeScript.colorGradient.colorKeys;
		GradientAlphaKey[] gAKeys = treeScript.colorGradient.alphaKeys;
		gCKeys [2].color = leafColor.ColorController.SelectedColor;
		treeScript.colorGradient.SetKeys (gCKeys, gAKeys);
		treeScript.Generate ();
	}

	public void SetBranchColor() {
		GradientColorKey[] gCKeys = treeScript.colorGradient.colorKeys;
		GradientAlphaKey[] gAKeys = treeScript.colorGradient.alphaKeys;
		gCKeys [0].color = branchColor.ColorController.SelectedColor;
		gCKeys [1].color = branchColor.ColorController.SelectedColor;
		treeScript.colorGradient.SetKeys (gCKeys, gAKeys);
		treeScript.Generate ();
	}

	public void Randomize() {
		treeScript.Randomize ();
	}

	private float GetPercentageOfTheWay(float percentage, float min, float max) {
		return (max - min) * percentage + min; 
	}


}
