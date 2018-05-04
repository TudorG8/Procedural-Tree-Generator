using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BranchSegment {
	TreeScript treeScript;
	[SerializeField] Vector3 center   ; // The center of this segment
	[SerializeField] Vector3 direction; // The direction the segment is pointing towards
	[SerializeField] int[]   points   ; // References to the vertices
	[SerializeField] int[]   colors   ; // References to the colors;
	[SerializeField] float   width    ; // Distance from the center to the points
	[SerializeField] float   height   ; // Distance from the previous segment

	public Vector3 Center    { get { return center   ; } set { center    = value; } }
	public Vector3 Direction { get { return direction; } set { direction = value; } }
	public int[]   Points    { get { return points   ; } set { points    = value; } }
	public int[]   Colors    { get { return colors   ; } set { colors    = value; } }
	public float   Width     { get { return width    ; } set { width     = value; } }
	public float   Height    { get { return height   ; } set { height    = value; } }

	public BranchSegment (TreeScript treeScript, Vector3 center, Vector3 directionTop, Vector3 directionFront, float width, float angles) {
		this.center = center;
		this.direction = directionTop;
		this.width = width;
		points = new int[4];

		Vector3 position = directionFront * (width / 2);

		for (int i = 0; i < 4; i++) {
			treeScript.vertices.Add (center + position);
			treeScript.colors  .Add (Color.white);
			points [i] = treeScript.vertices.Count - 1;

			position = UsefulMethods.RotateAroundAxis (position, directionTop, angles);
		}
	}


	public void AddHeight(float amount) {
		height += amount;
		center += direction * amount;
		for (int i = 0; i < points.Length; i++) {
			treeScript.vertices [points[i]] += direction * amount;
		}
	} 

	public void AddWidth(float amount) {
		width += amount;
		for (int i = 0; i < points.Length; i++) {
			Vector3 direction = (treeScript.vertices [points [i]] - center).normalized;
			treeScript.vertices [points [i]] += direction * amount;
		}
	}

	public static List<int> TriangulateSegments(BranchSegment top, BranchSegment bottom) {
		List<int> newTriangles = new List<int> ();
		for (int i = 0; i < bottom.Points.Length; i++) {
			int x1, x2, x3;
			x1 = bottom.Points[i];
			x2 = bottom.Points[(i + 1) % bottom.Points.Length];
			x3 = top   .Points[i];

			newTriangles.Add (x1);
			newTriangles.Add (x2);
			newTriangles.Add (x3);

			x1 = top   .Points[i];
			x2 = bottom.Points[(i + 1) % bottom.Points.Length];
			x3 = top   .Points[(i + 1) % bottom.Points.Length];

			newTriangles.Add (x1);
			newTriangles.Add (x2);
			newTriangles.Add (x3);
		}
		newTriangles.Add (top.Points[0]);
		newTriangles.Add (top.Points[1]);
		newTriangles.Add (top.Points[2]);

		newTriangles.Add (top.Points[0]);
		newTriangles.Add (top.Points[2]);
		newTriangles.Add (top.Points[3]);

		return newTriangles;
	}
}