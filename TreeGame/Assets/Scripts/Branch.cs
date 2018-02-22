using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Branch{
	TreeScript treeScript; 

	float angles;
	public float yRotation;
	public bool partOfTheOriginalBranch;
	[SerializeField] public bool finishedGrowing = false;
	[SerializeField] public float currentGrowth;
	[SerializeField] public List<BranchFragment> segments;
	[HideInInspector] public List<Branch        > children;

	public Branch(TreeScript treeScript) {
		this.treeScript = treeScript;
		segments = new List<BranchFragment> ();
		children = new List<Branch        > ();
		currentGrowth = treeScript.initialHeight;
	}

	public void GrowHeight() {
		if (finishedGrowing) {
			for (int i = 0; i < children.Count; i++) {
				children [i].GrowHeight ();
			}
			return;
		}
		
		if (currentGrowth < treeScript.GetDistanceBetweenSegments()) {
			float growth = treeScript.GetSegmentGrowthRate() * Time.deltaTime;
			currentGrowth += growth;
			segments [segments.Count - 1].AddHeight (growth);
		} 
		else {
			if (segments.Count == (treeScript.segments + 1)) {
				finishedGrowing = true;
				currentGrowth = 0;
				HandleChildren ();
				return;
			}

			CreateNewSegment (segments [segments.Count - 1].Rotation, 0f);
			TriangulateLastTwoSegments ();
			currentGrowth = currentGrowth % treeScript.GetDistanceBetweenSegments ();
		}
	}

	public void SetColors() {
		for (int i = 0; i < segments.Count; i++) {
			segments [i].SetColors ();
		}

		for (int i = 0; i < children.Count; i++) {
			children [i].SetColors ();
		}
	}
		
	void HandleChildren() {
		int childrenCount = treeScript.childrenChance.GetRandomWithCurve();
		int currentAngle = Random.Range (0, 360);
		int anglesBetweenBranches = 360 / childrenCount;

		if ((partOfTheOriginalBranch && childrenCount == 1) || treeScript.currentHeight <= treeScript.minimumHeight) {
			CreateCurvedBranch (0, 0, true);
			treeScript.currentHeight++;
		} 
		else {
			for (int i = 0; i < childrenCount; i++) {
				int angles = treeScript.angleChance.GetRandomWithCurve ();
				CreateCurvedBranch (angles, currentAngle, false);
				currentAngle += anglesBetweenBranches;
			}
		}
	}

	public void GrowWidth() {
		float growth = treeScript.widthGrowth * Time.deltaTime;
		int startingIndex = treeScript.IsBranchRoot (this) ? 0 : 1;
		for (int i = startingIndex; i < segments.Count; i++) {
			segments [i].AddWidth (growth);
		}

		for (int i = 0; i < children.Count; i++) {
			children [i].GrowWidth ();
		}
	}

	public void CopyFinalSegmentInto(Branch branch) {
		branch.segments.Add (segments [segments.Count - 1]);
		//GameObject.Instantiate (treeScript.testPrefab, segments [segments.Count - 1].Center, Quaternion.identity);
	}

	public void CreateNewSegment(Vector3 rotation, float height) {
		Vector3 angles = Quaternion.AngleAxis (360 / treeScript.sides, rotation).eulerAngles;
		Vector3 center = segments [segments.Count - 1].Center + segments [segments.Count - 1].Rotation * height;

		Vector3 rotationThing = Quaternion.Euler (90, 0, 0) * rotation;
		Vector3 position = center + rotationThing * (treeScript.initialWidth / 2);

		BranchFragment segment = new BranchFragment (treeScript, center, rotation, treeScript.sides);
		//GameObject.Instantiate (treeScript.testPrefab, segment.Center, Quaternion.identity);
		//GameObject.Instantiate (treeScript.testPrefab, segment.Center + segment.Rotation, Quaternion.identity);

		for (int i = 0; i < treeScript.sides; i++) {
			position = UsefullMethods.RotateAroundPoint (position, center, angles);
			//GameObject o = GameObject.Instantiate (treeScript.testPrefab, position, Quaternion.identity) as GameObject;
			//o.transform.localScale = new Vector3 (0.05f, 0.05f, 0.05f);
			treeScript.vertices.Add (position);
			treeScript.colors.Add (Color.white);
			segment.Points [i] = treeScript.vertices.Count - 1;
			segment.Colors [i] = treeScript.colors  .Count - 1;
		}
		segments.Add (segment);

		int random = Random.Range (0, 100);
		if (partOfTheOriginalBranch)
			random /= 10;
		if (treeScript.currentHeight > treeScript.minimumHeight && random < treeScript.chanceSegmentSpawns) {
			int currentAngle = Random.Range (0, 360);

			int anglesTest = 70;

			CreateCurvedBranch (anglesTest, currentAngle, false);
		}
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

		treeScript.triangles.Add (top.Points[0]);
		treeScript.triangles.Add (top.Points[1]);
		treeScript.triangles.Add (top.Points[2]);

		treeScript.triangles.Add (top.Points[0]);
		treeScript.triangles.Add (top.Points[2]);
		treeScript.triangles.Add (top.Points[3]);
	}

	public Branch CreateChildrenBranch(Vector3 direction, float height) {
		Branch branch = new Branch (treeScript);
		CopyFinalSegmentInto (branch);
		branch.CreateNewSegment (direction, height);
		branch.TriangulateLastTwoSegments ();
		children.Add (branch);
		return branch;
	}

	public void CreateStraightBranch() {
		CreateChildrenBranch (Vector3.up, 0f);
	}

	public void CreateCurvedBranch(float angles, float yAngles, bool originalBranch) {
		Vector3 rotation = segments [segments.Count - 1].Rotation;
		Vector3 perpendicular = Quaternion.Euler (90, 0, 0) * rotation;
		Vector3 rotatedPerpendicular = Quaternion.AngleAxis (yAngles + yRotation, rotation) * perpendicular;
		Vector3 actualRotation = Quaternion.AngleAxis (angles, rotatedPerpendicular) * rotation;
		Vector3 direction1 = Quaternion.Euler(angles, 0, 0) * rotation;

		/*
		GameObject obj;
		obj = GameObject.Instantiate (treeScript.testPrefab, segments [segments.Count - 1].Center + rotation, Quaternion.identity) as GameObject;
		obj.name = "original";
		obj = GameObject.Instantiate (treeScript.testPrefab, segments [segments.Count - 1].Center + perpendicular, Quaternion.identity) as GameObject;
		obj.name = "perpendicular";
		obj = GameObject.Instantiate (treeScript.testPrefab, segments [segments.Count - 1].Center + rotatedPerpendicular, Quaternion.identity) as GameObject;
		obj.name = "actual perpendicular";
		obj = GameObject.Instantiate (treeScript.testPrefab, segments [segments.Count - 1].Center + actualRotation, Quaternion.identity) as GameObject;
		obj.name = "rotation";
		*/

		Branch branch = CreateChildrenBranch (actualRotation, 0f);
		branch.CreateNewSegment (actualRotation, 0f);
		branch.TriangulateLastTwoSegments ();
		branch.angles = angles;
		branch.yRotation = yRotation + yAngles;
		branch.partOfTheOriginalBranch = originalBranch;
	}
}
