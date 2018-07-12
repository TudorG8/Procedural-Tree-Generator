using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MinMaxFloat {
	[SerializeField] AnimationCurve randomnessCurve;
	[SerializeField] float min;
	[SerializeField] float max;

	public float Min { get { return min; } }
	public float Max { get { return max; } }

	public float GetRandom() {
		float random = Random.Range (min, max + 1);

		return GetRandom ();
	}

	public float GetRandom(System.Random random) {
		float number = random.Next () * (max - min) + min;

		return number;
	}

	public float GetRandomWithCurve() {
		float random = Random.Range (0f, 1f);
		float result = randomnessCurve.Evaluate (random) * (max - min) + min;

		return result;
	}

	public float GetRandomWithCurve(System.Random random) {
		float number = (float) random.NextDouble ();
		float result = randomnessCurve.Evaluate (number) * (max - min) + min;

		return result;
	}

	public void TestValues() {
		Dictionary<float, int> values = new Dictionary<float, int> ();

		for (int i = 0; i < 10000; i++) {
			float random = GetRandomWithCurve ();
			if (!values.ContainsKey (random))
				values [random] = 1;
			else
				values [random]++;
		}

		foreach (KeyValuePair<float, int> pair in values) {
			Debug.Log (pair.Key + " " + pair.Value / 10000f + "%");
		}
	}
}
