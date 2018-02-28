using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Branch{
	[SerializeField] float yRotation              ; // Rotation around the y axis of the current branch
	[SerializeField] bool  partOfTheOriginalBranch; // For now, the original branch is the first branch to be created
	[SerializeField] bool  finishedGrowing        ; // Whether the branch finished growing all of its segments
	[SerializeField] float currentGrowth          ; // The amount the branch has grown from its last segment

	TreeScript           treeScript; // The tree script holds settings required to calculate branch growth
	List<BranchSegment>  segments  ; // Segments are used to hold vertice references
	List<Branch>         children  ; // Any branch that was created with this branch as its parent

	public Branch(TreeScript treeScript, bool partOfTheOriginalBranch) {
		this.treeScript = treeScript;

		segments = new List<BranchSegment> ();
		children = new List<Branch        > ();

		this.partOfTheOriginalBranch = partOfTheOriginalBranch;
	}

	BranchSegment GetFinalSegment() {
		return segments [segments.Count - 1];
	}

	/**
	 * To simulate realistic growth in trees, only the most recent branches will ever grow in height.
	 * This means that once a branch has grown all the way, no more growth will happen in height.
	 * Since each branch is made of many segments, each step we check if we reached the points where we want a new
	 * segment, at which point we actually create it. 
	 * 	Each time a segment is created, a new branch may be created.
	 */
	public void GrowHeight() {
		if (finishedGrowing) {
			// Recursively call the same method on children, which will eventually make the right branch grow
			for (int i = 0; i < children.Count; i++) {
				children [i].GrowHeight ();
			}
			return;
		}
		
		if (currentGrowth < treeScript.GetDistanceBetweenSegments()) {
			float growth = treeScript.GetSegmentGrowthRate() * Time.deltaTime;
			currentGrowth += growth;
			GetFinalSegment().AddHeight (growth);
		} 
		else {
			// The growth may have overshot at this point, so need to correct it.
			float overGrowth = GetFinalSegment().Height - treeScript.GetDistanceBetweenSegments();
			GetFinalSegment().AddHeight (-overGrowth);

			// Check if is the final segment
			if (segments.Count == (treeScript.segments + 1)) {
				finishedGrowing = true;
				currentGrowth = 0;
				OnBranchGrowthFinished ();
				return;
			}

			// Not the final segment, so make a new one
			CreateNewSegment (GetFinalSegment().Rotation, 0f);
			TriangulateLastTwoSegments ();
			currentGrowth = currentGrowth % treeScript.GetDistanceBetweenSegments ();

			//OnSegmentGrowth ();
		}
	}

	/**
	 * Growth happens every step, where each segment grows a little wider.
	 * Recursively calls the same method on all children.
	 */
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

	/**
	 * Calculate the colors of each segment.
	 * Recursively calls the same method on all children.
	 */
	public void CalculateColors() {
		for (int i = 0; i < segments.Count; i++) {
			segments [i].CalculateColors ();
		}

		for (int i = 0; i < children.Count; i++) {
			children [i].CalculateColors ();
		}
	}

	public void CopyFinalSegmentInto(Branch branch) {
		branch.segments.Add (segments [segments.Count - 1]);
	}

	public void CreateSegment(Vector3 center, Vector3 rotation, Vector3 angles, float width) {
		BranchSegment segment = new BranchSegment (treeScript, center, rotation, treeScript.sides);

		Vector3 perpendicular = Quaternion.Euler (90, 0, 0) * rotation;
		Vector3 position = center + perpendicular * (width / 2);

		for (int i = 0; i < treeScript.sides; i++) {
			position = UsefulMethods.RotateAroundPoint (position, center, angles);

			treeScript.vertices.Add (position);
			treeScript.colors.Add (Color.white);
			segment.Points [i] = treeScript.vertices.Count - 1;
			segment.Colors [i] = treeScript.colors  .Count - 1;
		}

		segments.Add (segment);
	}
	public void CreateNewSegment(Vector3 rotation, float height) {
		Vector3 angles = Quaternion.AngleAxis (360 / treeScript.sides, rotation).eulerAngles;
		Vector3 center = GetFinalSegment().Center + GetFinalSegment().Rotation * height;

		SpawnTestPrefab (center, Color.black, Vector3.one * 0.05f, treeScript.transform);

		CreateSegment (center, rotation, angles, treeScript.initialWidth);
	}

	public void TriangulateLastTwoSegments() {
		TriangulateSegments (GetFinalSegment(), segments [segments.Count - 2]);
	}

	public void TriangulateSegments(BranchSegment top, BranchSegment bottom) {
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

	void OnBranchGrowthFinished () {
		int childrenCount = treeScript.randomTest3.GetRandom ();
		int currentAngle = Random.Range (0, 360);
		int anglesBetweenBranches = 360 / childrenCount;

		if ((partOfTheOriginalBranch && childrenCount == 1) || treeScript.currentHeight <= treeScript.minimumHeight) {
			CreateNewBranch (20, 0, true);
			treeScript.currentHeight++;
		} 
		else {
			for (int i = 0; i < childrenCount; i++) {
				int angles = treeScript.angleChance.GetRandomWithCurve ();
				CreateNewBranch (angles, currentAngle, false);
				currentAngle += anglesBetweenBranches;
			}
		}
	}

	public void OnSegmentGrowth() {
		if(treeScript.currentHeight > treeScript.minimumHeight) {
			int branchesToGrow = partOfTheOriginalBranch ? treeScript.randomTest2.GetRandom () : treeScript.randomTest.GetRandom ();

			if (branchesToGrow == 0)
				return;
			
			int currentAngle = Random.Range (0, 360);
			int angles = 360 / branchesToGrow;
			for (int i = 0; i < branchesToGrow; i++) {
				CreateNewBranch (70, currentAngle, false);
				currentAngle += angles;
			}
		}
	}

	/**
	 * The process for creating a new branch is the following:
	 * 	Rotate yAngles around the y axis of the branch, which is rotation.
	 * 	Rotate xAngles in the direction given by the previous step.
	 * 	Create a new branch
	 * 	Copy the final segment of the previous branch into it.
	 * 	Create two new segments
	 * 	Triangulate everything between the segments.
	 */
	public void CreateNewBranch(float xAngles, float yAngles, bool partOfTheOriginalBranch) {
		Vector3 rotation = GetFinalSegment().Rotation;
		Vector3 perpendicular = (rotation == Vector3.up) ? Vector3.right : Vector3.Cross(Vector3.up, rotation).normalized;//Quaternion.Euler (0, 0, 90) * rotation;
		if (rotation == Vector3.down) {
			perpendicular = Vector3.Cross(rotation, Vector3.up).normalized;
		}
		Vector3 rotatedPerpendicular = Quaternion.AngleAxis (yAngles + yRotation, rotation) * perpendicular;
		Vector3 actualRotation = Quaternion.AngleAxis (xAngles, rotatedPerpendicular) * rotation;

		GameObject parent = GameObject.Instantiate (treeScript.testPrefab, GetFinalSegment ().Center, Quaternion.identity) as GameObject;
		SpawnTestPrefab (GetFinalSegment ().Center + rotation, Color.red, Vector3.one * 0.05f, parent.transform);
		SpawnTestPrefab (GetFinalSegment ().Center + perpendicular, Color.green, Vector3.one * 0.05f, parent.transform);
		SpawnTestPrefab (GetFinalSegment ().Center + rotatedPerpendicular, Color.blue, Vector3.one * 0.2f, parent.transform);
		SpawnTestPrefab (GetFinalSegment ().Center + actualRotation, Color.cyan, Vector3.one * 0.05f, parent.transform);

		Branch branch = new Branch (treeScript, partOfTheOriginalBranch);
		branch.yRotation = yRotation + yAngles;

		CopyFinalSegmentInto (branch);
		branch.CreateNewSegment (actualRotation, 0f);
		branch.TriangulateLastTwoSegments ();
		branch.CreateNewSegment (actualRotation, 0f);
		branch.TriangulateLastTwoSegments ();

		children.Add (branch);
	}

	public void SpawnTestPrefab(Vector3 position, Color color, Vector3 scale, Transform parent) {
		GameObject obj = GameObject.Instantiate (treeScript.testPrefab, position, Quaternion.identity) as GameObject;
		obj.transform.localScale = scale;
		obj.GetComponent<MeshRenderer> ().material.color = color;
		obj.transform.SetParent (parent);
	}
}
