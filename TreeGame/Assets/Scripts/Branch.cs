using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Branch{
	public TreeScript treeScript;

	[SerializeField] public float currentGrowth;
	[SerializeField] public List<BranchFragment> segments;
	[SerializeField] public List<Branch        > children;

	public Branch(TreeScript treeScript) {
		this.treeScript = treeScript;
		segments = new List<BranchFragment> ();
		children = new List<Branch        > ();
		currentGrowth = treeScript.initialHeight;
	}

	public void GrowHeight(float height) {
		if (currentGrowth < 1.0f) {
			float growth = height * Time.deltaTime;
			currentGrowth += growth;
			segments [segments.Count - 1].AddHeight (growth);
		} 
		else {
			CreateNewSegment ();
			TriangulateLastTwoSegments ();
			currentGrowth = treeScript.initialHeight;
		}
	}

	public void CopyFinalSegmentInto(Branch branch) {
		branch.segments.Add (segments [segments.Count - 1]);
	}

	public void CreateNewSegment() {
		Vector3 angles = new Vector3(0, 360 / treeScript.sides, 0);
		Vector3 center = segments [segments.Count - 1].Center + new Vector3 (0, treeScript.initialHeight, 0);
		Vector3 position = center + new Vector3 (0, 0, treeScript.initialWidth);
		BranchFragment segment = new BranchFragment (treeScript, center, treeScript.sides);

		for (int i = 0; i < treeScript.sides; i++) {
			position = UsefullMethods.RotateAroundPoint (position, center, angles);
			treeScript.vertices.Add (position);
			segment.Points [i] = treeScript.vertices.Count - 1;
		}
		segments.Add (segment);
	}

	public void TriangulateLastTwoSegments() {
		TriangulateSegments (segments [segments.Count - 1], segments [segments.Count - 2]);
	}

	public void TriangulateSegments(BranchFragment top, BranchFragment bottom) {
		int sides = treeScript.sides;
		for (int i = 0; i < bottom.Points.Length; i++) {
			int x1, x2, x3;
			x1 = bottom.Points[i];
			x2 = bottom.Points[(i + 1) % sides];
			x3 = top   .Points[i];

			treeScript.triangles.Add (x1);
			treeScript.triangles.Add (x2);
			treeScript.triangles.Add (x3);

			x1 = top   .Points[i];
			x2 = bottom.Points[(i + 1) % sides];
			x3 = top   .Points[(i + 1) % sides];

			treeScript.triangles.Add (x1);
			treeScript.triangles.Add (x2);
			treeScript.triangles.Add (x3);
		}
	}

	public void CreateStraightBranch() {
		Branch branch = new Branch (treeScript);
		CopyFinalSegmentInto (branch);
		branch.CreateNewSegment ();
		branch.TriangulateLastTwoSegments ();
	}
}
