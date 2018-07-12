using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Branch{
	[SerializeField] public Vector3 directionTop  ;
	[SerializeField] public Vector3 directionFront;
	[SerializeField] public bool  partOfTheOriginalBranch; // For now, the original branch is the first branch to be created
	[SerializeField] bool  finishedGrowing        ; // Whether the branch finished growing all of its segments
	[SerializeField] float currentGrowth          ; // The amount the branch has grown from its last segment
	[SerializeField] Vector2 scale;
	public int level;
	public bool end;

	TreeScript           treeScript; // The tree script holds settings required to calculate branch growth
	public List<BranchSegment>  segments  ; // Segments are used to hold vertice references
	public List<Branch>         children  ; // Any branch that was created with this branch as its parent
	public List<List<Triangle>> triangles;

	public Branch(TreeScript treeScript, Vector3 directionTop, Vector3 directionFront, float currentGrowth) {
		this.directionTop   = directionTop;
		this.directionFront = directionFront;
		this.currentGrowth  = currentGrowth;
		this.treeScript     = treeScript;

		segments = new List<BranchSegment> ();
		children = new List<Branch       > ();
		triangles = new List<List<Triangle>> ();
	}

	/**
	 * Rotate the given directionFront yAngles around the directionTop axis.
	 */
	public static KeyValuePair<Vector3, Vector3> RotateDirections(Vector3 directionTop, Vector3 directionFront, float yAngles, float xAngles) {
		Vector3 newDirectionTop   = directionTop  ;
		Vector3 newDirectionFront = directionFront;

		newDirectionFront = UsefulMethods.RotateAroundAxis (directionFront, directionTop, yAngles);

		Vector3 perpendicular = UsefulMethods.RotateAroundAxis (newDirectionFront, directionTop, 90);

		newDirectionTop   = UsefulMethods.RotateAroundAxis (newDirectionTop  , perpendicular, xAngles);
		newDirectionFront = UsefulMethods.RotateAroundAxis (newDirectionFront, perpendicular, xAngles);

		return new KeyValuePair<Vector3, Vector3> (newDirectionTop, newDirectionFront);
	}

	public static Branch CreateNewBranch(
		TreeScript treeScript, 
		Vector3 center, 
		Vector3 directionTop, 
		Vector3 directionFront
	) {
		Vector2 bottomScale = Vector2.one;
		Vector2 topScale    = Vector2.one * treeScript.scaleChance.GetRandomWithCurve (treeScript.random);
		Branch branch = CreateNewBranch (treeScript, center, directionTop, directionFront, directionTop, directionFront, bottomScale, topScale, 1);
		branch.partOfTheOriginalBranch = true;
		return branch;
	}

	public static Branch CreateNewBranch(
		TreeScript treeScript, 
		Vector3 center, 
		Vector3 directionTop, 
		Vector3 directionFront, 
		Vector3 newDirectionTop, 
		Vector3 newDirectionFront, 
		Vector2 scaleOld,
		Vector2 scaleNew,
		int level
	) {
		Vector3 newCenter = center + newDirectionTop * treeScript.height * scaleOld.y;

		Branch newBranch = new Branch (treeScript, newDirectionTop, newDirectionFront, treeScript.height * scaleOld.y);
		newBranch.level = level;

		BranchSegment firstSegment  = new BranchSegment (treeScript, center   , directionTop   , directionFront   , scaleOld);
		BranchSegment secondSegment = new BranchSegment (treeScript, newCenter, newDirectionTop, newDirectionFront, scaleNew);

		List<Triangle> newTriangles = BranchSegment.TriangulateSegments (firstSegment, secondSegment);

		newBranch.triangles.Add (newTriangles);

		newBranch.segments.Add (firstSegment);
		newBranch.segments.Add (secondSegment);

		treeScript.meshData.triangleList.AddRange (newTriangles);

		return newBranch;
	}

	public List<Branch> GenerateChildren(System.Random random) {
		if (children.Count == 0 && !end) {
			int childrenCount = treeScript.childrenChance.GetRandom (random);
			float angle = (float) random.NextDouble () * 360;
			float angleDif = 360 / childrenCount;
			float sideAngle = 360 / treeScript.sides;

			if (level < 2) {
				childrenCount = 1;
			} 
			else {
				if (partOfTheOriginalBranch && childrenCount != 1) {
					partOfTheOriginalBranch = false;
				}
			}

			for (int i = 0; i < childrenCount; i++) {
				int yAngles = RoundToClosestMultiplier ((int)angle, (int)sideAngle);
				float angles = 0f;
				if (!partOfTheOriginalBranch) {angles = treeScript.angleChance.GetRandomWithCurve (random);}

				KeyValuePair<Vector3, Vector3> newDirections = RotateDirections (directionTop, directionFront, yAngles, angles);
				Vector3 rotatedFront = UsefulMethods.RotateAroundAxis (directionFront, directionTop, yAngles);
				Vector2 newScale = treeScript.scaleChance.GetRandomWithCurve (random) * segments [segments.Count - 1].Scale;
					
				Branch child = CreateNewBranch (treeScript, segments [segments.Count - 1].Center, directionTop, rotatedFront, newDirections.Key, newDirections.Value, segments [segments.Count - 1].Scale, newScale, level + 1);

				if (newScale.x < 0.1) {
					child.end = true;
				}


				children.Add (child);


				child.partOfTheOriginalBranch = partOfTheOriginalBranch;


				angle += angleDif;
			}
			return children;
		}
		return new List<Branch>();
	}

	private int RoundToClosestMultiplier(int number, int multiplier) {
		float x = (float)number / multiplier;
		return (int)(Mathf.Round (x) * multiplier);
	}
}