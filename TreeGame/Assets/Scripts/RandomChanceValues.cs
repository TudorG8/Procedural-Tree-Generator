using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RandomChanceValues {
	[System.Serializable]
	public class RandomPoint {
		public int value;
		public int percentage;
		public float chance;
	}

	public List<RandomPoint> points;

	public void OnValidate() {
		Debug.Log ("yes");
		float totalValues = 0;
		points.ForEach (delegate(RandomPoint point) {
			totalValues += point.percentage;
		});

		if (totalValues == 0)
			return;
		
		points.ForEach (delegate(RandomPoint point) {
			point.chance = point.percentage / totalValues;
		});
	}
}