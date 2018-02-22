using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BranchFragment {
	TreeScript treeScript;
	[SerializeField] Vector3 center  ;
	[SerializeField] Vector3 rotation;
	[SerializeField] int[]   points  ;
	[SerializeField] int[]   colors  ;
	public float width;
	public BranchFragment (TreeScript treeScript, Vector3 center, Vector3 rotation, int size) {
		width = treeScript.initialWidth;
		this.center     = center    ;
		this.rotation   = rotation  .normalized;
		this.treeScript = treeScript;
		points = new int[size];
		colors = new int[size]; 
	}

	public Vector3 Center { get { return center; } set { center = value; } }
	public Vector3 Rotation { get { return rotation; } set { center = rotation; } }
	public int[]   Points { get { return points; } set { points = value; } }
	public int[]   Colors { get { return colors; } set { colors = value; } }

	public void AddHeight(float amount) {
		center += rotation * amount;
		for (int i = 0; i < points.Length; i++) {
			treeScript.vertices [points[i]] += rotation * amount;
		}
	} 

	public void AddWidth(float amount) {
		width += amount;
		for (int i = 0; i < points.Length; i++) {
			Vector3 direction = (treeScript.vertices [points [i]] - center).normalized;
			treeScript.vertices [points [i]] += direction * amount;
		}
	}

	public void SetColors() {
		for (int i = 0; i < colors.Length; i++) {
			treeScript.colors [colors [i]] = treeScript.colorGradient.Evaluate (1 - width / treeScript.maxWidth);
		}
	}
}