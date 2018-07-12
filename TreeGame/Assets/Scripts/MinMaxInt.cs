using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MinMaxInt{
	[SerializeField] AnimationCurve randomnessCurve;
	[SerializeField] int min;
	[SerializeField] int max;

	public int Min { get { return min; } }
	public int Max { get { return max; } }

	public int GetRandom() {
		int random = Random.Range (min, max + 1);

		return random;
	}

	public int GetRandom(System.Random random) {
		int number = random.Next (min, max + 1);

		return number;
	}

	public int GetRandomWithCurve() {
		float random = Random.Range (0f, 1f);
		int result = (int)(randomnessCurve.Evaluate (random) * (max - min)) + min;

		return result;
	}

	public int GetRandomWithCurve(System.Random random) {
		float number = (float) random.NextDouble ();
		int result = (int)(randomnessCurve.Evaluate (number) * (max - min)) + min;

		return result;
	}

	public void TestValues() {
		Dictionary<int, int> values = new Dictionary<int, int> ();

		for (int i = 0; i < 10000; i++) {
			int random = GetRandomWithCurve ();
			if (!values.ContainsKey (random))
				values [random] = 1;
			else
				values [random]++;
		}

		foreach (KeyValuePair<int, int> pair in values) {
			Debug.Log (pair.Key + " " + pair.Value / 10000f + "%");
		}
	}
}
