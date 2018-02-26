using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BranchSegment {
	TreeScript treeScript;
	[SerializeField] Vector3 center  ; // The center of this segment
	[SerializeField] Vector3 rotation; // The direction the segment is pointing towards
	[SerializeField] int[]   points  ; // References to the vertices
	[SerializeField] int[]   colors  ; // References to the colors;
	[SerializeField] float   width   ; // Distance from the center to the points
	[SerializeField] float   height  ; // Distance from the previous segment
	public BranchSegment (TreeScript treeScript, Vector3 center, Vector3 rotation, int size) {
		width = treeScript.initialWidth;
		this.center     = center    ;
		this.rotation   = rotation  .normalized;
		this.treeScript = treeScript;
		points = new int[size];
		colors = new int[size]; 
	}

	public Vector3 Center   { get { return center  ; } set { center   = value; } }
	public Vector3 Rotation { get { return rotation; } set { rotation = value; } }
	public int[]   Points   { get { return points  ; } set { points   = value; } }
	public int[]   Colors   { get { return colors  ; } set { colors   = value; } }
	public float   Width    { get { return width   ; } set { width    = value; } }
	public float   Height   { get { return height  ; } set { height   = value; } }

	public void AddHeight(float amount) {
		height += amount;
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

	public void CalculateColors() {
		for (int i = 0; i < colors.Length; i++) {
			treeScript.colors [colors [i]] = treeScript.colorGradient.Evaluate (1 - width / treeScript.maxWidth);
		}
	}
}