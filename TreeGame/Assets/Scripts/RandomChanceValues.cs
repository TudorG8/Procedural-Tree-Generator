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

		public override string ToString () {
			return string.Format ("[RandomPoint [{0}][{1}][{2}]]", value, percentage, chance);
		}
	}

	public List<RandomPoint> points;

	public void OnValidate() {
		float totalValues = 0;
		points.ForEach (delegate(RandomPoint point) {
			totalValues += point.percentage;
		});

		if (totalValues == 0)
			return;
		
		points.ForEach (delegate(RandomPoint point) {
			point.chance = point.percentage / totalValues * 100;
		});
	}

	public int GetRandom() {
		List<RandomPoint> pointsCopy = new List<RandomPoint> (points);
		pointsCopy.Sort ((a, b) => (
			a.chance.CompareTo(b.chance)
		));
	
		int random = Random.Range (0, 100);
		float valueSoFar = 0;
		for (int i = 0; i < pointsCopy.Count; i++) {
			valueSoFar += pointsCopy [i].chance;
			if (random < valueSoFar) {
				return pointsCopy [i].value;
			}
		}
		Debug.LogError ("Failed to get random value");
		return 0;
	}


	public int GetRandom(System.Random random) {
		List<RandomPoint> pointsCopy = new List<RandomPoint> (points);
		pointsCopy.Sort ((a, b) => (
			a.chance.CompareTo(b.chance)
		));

		int number = random.Next (0, 100);
		float valueSoFar = 0;
		for (int i = 0; i < pointsCopy.Count; i++) {
			valueSoFar += pointsCopy [i].chance;
			if (number < valueSoFar) {
				return pointsCopy [i].value;
			}
		}
		Debug.LogError ("Failed to get random value");
		return 0;
	}

	public void TestRandomValues() {
		Dictionary<int, int> chances = new Dictionary<int, int> ();
		for (int i = 0; i < 10000; i++) {
			int value = GetRandom ();
			if (!chances.ContainsKey (value)) {
				chances [value] = 1;
			} 
			else {
				chances [value]++;
			}
		}
		foreach (KeyValuePair<int, int> pair in chances) {
			Debug.Log (pair.Key + " " + pair.Value / 10000f * 100 + "%");
		}
	}
}