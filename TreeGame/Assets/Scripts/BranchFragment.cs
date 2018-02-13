using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BranchFragment {
	[SerializeField] TreeScript treeScript;
	[SerializeField] Vector3 center;
	[SerializeField] int[]   points;
	public BranchFragment (TreeScript treeScript, Vector3 center, int size) {
		this.center = center;
		this.treeScript = treeScript;
		points = new int[size];
	}

	public Vector3 Center { get { return center; } set { center = value; } }
	public int[]   Points { get { return points; } set { points = value; } }

	public void AddHeight(float amount) {
		center += new Vector3 (0, amount, 0);
		for (int i = 0; i < points.Length; i++) {
			treeScript.vertices [points[i]] += new Vector3 (0, amount, 0);
		}
	}
}