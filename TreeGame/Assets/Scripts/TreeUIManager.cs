using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TreeGenerator {
	/**
	 * Provide methods that UI elements shall call when their value changes.
	 */
	public class TreeUIManager : MonoBehaviour {
		[SerializeField] TreeScript treeScript;
		[SerializeField] Rotate rotateScript;
		[SerializeField] CameraScript cameraScript;
		[SerializeField] ColorControllerUI leafColor;
		[SerializeField] ColorControllerUI branchColor;
		[SerializeField] MinMaxSlider angleSlider;
		[SerializeField] MinMaxSlider percentageSlider;
		[SerializeField] List<Slider> childrenChanceSliders;
		[SerializeField] Slider widthSlider;
		[SerializeField] Slider heightSlider;
		[SerializeField] Slider sidesSlider;
		[SerializeField] Slider speedSlider;
		[SerializeField] Slider cameraSlider;
		[SerializeField] Slider minimumHeightSlider;
		[SerializeField] bool locked;

		void Start() {
			treeScript.Generate ();

			treeScript.width = UsefulMethods.GetValueBetweenMinMax (widthSlider.value, 0.5f, 4);
			treeScript.height = UsefulMethods.GetValueBetweenMinMax  (heightSlider.value, 1, 6);
			treeScript.sides = (int)sidesSlider.value;
			rotateScript.Speed = UsefulMethods.GetValueBetweenMinMax  (speedSlider.value, 0, 80);
			cameraScript.Percentage = cameraSlider.value;
			treeScript.minimumHeight = (int)UsefulMethods.GetValueBetweenMinMax  (minimumHeightSlider.value, 1, 4);
			treeScript.angleChance.Min = (int)UsefulMethods.GetValueBetweenMinMax  (angleSlider.CurrentMin, 5, 45);
			treeScript.angleChance.Max = (int)UsefulMethods.GetValueBetweenMinMax  (angleSlider.CurrentMax, 5, 45);
			treeScript.scaleChance.Min = UsefulMethods.GetValueBetweenMinMax  (percentageSlider.CurrentMin, 0.35f, 0.90f);
			treeScript.scaleChance.Max = UsefulMethods.GetValueBetweenMinMax  (percentageSlider.CurrentMax, 0.35f, 0.90f);

			treeScript.Generate ();
			SetLeafColor ();
			SetBranchColor ();

		}

		public void SetGrowthPercentage(float percentage) {
			if (locked) return;
			else locked = true;

			treeScript.SetToStage (percentage);

			locked = false;
		}

		public void SetWidth(float percentage) {
			if (locked) return;
			else locked = true;

			treeScript.width = UsefulMethods.GetValueBetweenMinMax (percentage, 0.5f, 4);
			treeScript.Generate ();

			locked = false;
		}

		public void SetHeight(float percentage) {
			if (locked) return;
			else locked = true;

			treeScript.height = UsefulMethods.GetValueBetweenMinMax  (percentage, 1, 6);
			treeScript.Generate ();

			locked = false;
		}

		public void SetSides(float percentage) {
			if (locked) return;
			else locked = true;

			treeScript.sides = (int)percentage;
			treeScript.Generate ();

			locked = false;
		}

		public void SetRotationSpeed(float percentage) {
			if (locked) return;
			else locked = true;

			rotateScript.Speed = UsefulMethods.GetValueBetweenMinMax  (percentage, 0, 80);

			locked = false;
		}

		public void SetZoomAmount(float percentage) {
			if (locked) return;
			else locked = true;

			cameraScript.Percentage = percentage;

			locked = false;
		}

		public void SetMinimumHeight(float percentage) {
			if (locked) return;
			else locked = true;

			treeScript.minimumHeight = (int)UsefulMethods.GetValueBetweenMinMax  (percentage, 1, 4);
			treeScript.Generate ();

			locked = false;
		}

		public void SetBranchAngle() {
			if (locked) return;
			else locked = true;

			treeScript.angleChance.Min = (int)UsefulMethods.GetValueBetweenMinMax  (angleSlider.CurrentMin, 5, 45);
			treeScript.angleChance.Max = (int)UsefulMethods.GetValueBetweenMinMax  (angleSlider.CurrentMax, 5, 45);
			treeScript.Generate ();

			locked = false;
		}

		public void SetBranchPercentage() {
			if (locked) return;
			else locked = true;

			treeScript.scaleChance.Min = UsefulMethods.GetValueBetweenMinMax  (percentageSlider.CurrentMin, 0.35f, 0.90f);
			treeScript.scaleChance.Max = UsefulMethods.GetValueBetweenMinMax  (percentageSlider.CurrentMax, 0.35f, 0.90f);
			treeScript.Generate ();

			locked = false;
		}

		public void SetChildrenChance() {
			if (locked) return;
			else locked = true;

			List<RandomChanceValues.RandomPoint> randomPoints = new List<RandomChanceValues.RandomPoint> ();
			for (int i = 0; i < childrenChanceSliders.Count; i++) {
				int percentage =(int)UsefulMethods.GetValueBetweenMinMax  (childrenChanceSliders[i].value, 0, 100);
				randomPoints.Add(new RandomChanceValues.RandomPoint(i + 1, percentage));
			}
			treeScript.childrenChance.points = randomPoints;
			treeScript.childrenChance.OnValidate ();
			treeScript.Generate ();

			locked = false;
		}

		public void SetLeafColor() {
			if (locked) return;
			else locked = true;

			GradientColorKey[] gCKeys = treeScript.colorGradient.colorKeys;
			GradientAlphaKey[] gAKeys = treeScript.colorGradient.alphaKeys;
			gCKeys [2].color = leafColor.ColorController.SelectedColor;
			treeScript.colorGradient.SetKeys (gCKeys, gAKeys);
			treeScript.Generate ();

			locked = false;
		}

		public void SetBranchColor() {
			if (locked) return;
			else locked = true;

			GradientColorKey[] gCKeys = treeScript.colorGradient.colorKeys;
			GradientAlphaKey[] gAKeys = treeScript.colorGradient.alphaKeys;
			gCKeys [0].color = branchColor.ColorController.SelectedColor;
			gCKeys [1].color = branchColor.ColorController.SelectedColor;
			treeScript.colorGradient.SetKeys (gCKeys, gAKeys);
			treeScript.Generate ();

			locked = false;
		}

		public void Randomize() {
			if (locked) return;
			else locked = true;

			treeScript.Randomize ();

			locked = false;
		}
	}
}