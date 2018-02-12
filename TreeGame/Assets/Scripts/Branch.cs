using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Branch{
	public TreeScript treeScript;
	public Vector3 centerBottom;
	public Vector3 centerTop   ;
	public List<int> verticeIndexes = new List<int>();
	public List<int> triangles      = new List<int>();
	public Branch childBranch;

	[SerializeField] public List<BranchFragment> segments;

	public List<Vector3> GrowHeight(List<Vector3> vertices, float height) {
		for (int i = treeScript.sides; i < treeScript.sides * 2; i++) {
			vertices[verticeIndexes[i]] += new Vector3 (0, height * Time.deltaTime, 0);
		}
		centerTop += new Vector3 (0, height * Time.deltaTime, 0);
		return vertices;
	}

	public List<Vector3> GrowWidth (List<Vector3> vertices, Vector3 center, float width) {
		for (int i = 0; i < treeScript.sides; i++) {
			Vector3 vertix = vertices [verticeIndexes[i]];
			vertix.y = 0;
			Vector3 increase = (vertix - center).normalized * width;
			vertices [verticeIndexes[i]] += increase * Time.deltaTime;
		}
		return vertices;
	}
	/*
	public void CreateNewSegment() {
		Vector3 angles = new Vector3(0, 360 / treeScript.sides, 0);
		Vector3 center = segments [segments.Count - 1].Center + new Vector3 (0, treeScript.initialHeight, 0);
		Vector3 position = center + new Vector3 (0, treeScript.initialWidth, 0);
		BranchFragment segment = new BranchFragment (center, treeScript.sides);
		for (int i = 0; i < treeScript.sides; i++) {
			position = UsefullMethods.RotateAroundPoint (position, center, angles);
			treeScript.vertices.Add (position);
			segment.Points [i] = i + treeScript.latestIndex + 1;
		}
		segments.Add (segment);
	}

	public void TriangulateSegments(BranchFragment bottom, BranchFragment top) {
		int sides = treeScript.sides;
		for (int i = 0; i < bottom.Points; i++) {
			int botIndex = bottom.Points [i];
			int topIndex = top   .Points [i];
			int x1, x2, x3;
			x1 = botIndex + i % sides;
			x2 = botIndex + (i + 1) % sides;
			x3 = topIndex + i % sides;

			triangles.Add (x1);
			triangles.Add (x2);
			triangles.Add (x3);

			x1 = topIndex + i % sides;
			x2 = botIndex + (i + 1) % sides;
			x3 = topIndex + (i + 1) % sides;

			triangles.Add (x1);
			triangles.Add (x2);
			triangles.Add (x3);
		}
	}*/

	public void CreateBranch() {
		Vector3 angles = new Vector3(0, 360 / treeScript.sides, 0);

		childBranch = new Branch ();
		childBranch.treeScript = treeScript;
		childBranch.centerBottom = centerTop;

		// Add old vertices
		for (int i = 0; i < treeScript.sides; i++) {
			childBranch.verticeIndexes.Add (treeScript.latestIndex - treeScript.sides + 1 + i);
		}

		// Generate top vertices
		childBranch.centerTop = childBranch.centerBottom + new Vector3 (0, treeScript.initialHeight, 0);
		Vector3 newPosition = childBranch.centerTop + new Vector3 (0, 0, treeScript.initialWidth * treeScript.percentageEnd);
		for (int i = 0; i < treeScript.sides; i++) {
			newPosition = UsefullMethods.RotateAroundPoint (newPosition, childBranch.centerTop, angles);
			treeScript.vertices.Add (newPosition);
			childBranch.verticeIndexes.Add (i + treeScript.latestIndex + 1);
		}

		// Generate triangles
		int botIndex = treeScript.latestIndex - treeScript.sides + 1;
		int topIndex = treeScript.latestIndex + 1;
		for (int i = 0; i < treeScript.sides; i++) {
			int x1, x2, x3;
			x1 = botIndex + i % treeScript.sides;
			x2 = botIndex + (i + 1) % treeScript.sides;
			x3 = topIndex + i % treeScript.sides;

			childBranch.triangles.Add (x1);
			childBranch.triangles.Add (x2);
			childBranch.triangles.Add (x3);

			x1 = topIndex + i % treeScript.sides;
			x2 = botIndex + (i + 1) % treeScript.sides;
			x3 = topIndex + (i + 1) % treeScript.sides;

			childBranch.triangles.Add (x1);
			childBranch.triangles.Add (x2);
			childBranch.triangles.Add (x3);
		}

		treeScript.latestIndex = topIndex + treeScript.sides - 1;
		treeScript.triangles.AddRange (childBranch.triangles);
		treeScript.SetMesh (treeScript.vertices, treeScript.triangles);
	}
}
