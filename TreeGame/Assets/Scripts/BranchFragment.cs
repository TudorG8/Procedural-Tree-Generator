using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BranchFragment {
	[SerializeField] Vector3 center;
	[SerializeField] int[]   points;
	public BranchFragment (Vector3 center, int size) {
		points = new int[size];
	}

	public Vector3 Center { get { return center; } set { center = value; } }
	public int[]   Points { get { return points; } set { points = value; } }
}