using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Branch{
	[SerializeField] public Vector3 directionTop  ;
	[SerializeField] public Vector3 directionFront;
	[SerializeField] float yRotation              ; // Rotation around the y axis of the current branch
	[SerializeField] bool  partOfTheOriginalBranch; // For now, the original branch is the first branch to be created
	[SerializeField] bool  finishedGrowing        ; // Whether the branch finished growing all of its segments
	[SerializeField] float currentGrowth          ; // The amount the branch has grown from its last segment

	TreeScript           treeScript; // The tree script holds settings required to calculate branch growth
	List<BranchSegment>  segments  ; // Segments are used to hold vertice references
	List<Branch>         children  ; // Any branch that was created with this branch as its parent

	public Branch(TreeScript treeScript, Vector3 directionTop, Vector3 directionFront, float currentGrowth) {
		this.directionTop   = directionTop;
		this.directionFront = directionFront;
		this.currentGrowth  = currentGrowth;
		this.treeScript     = treeScript;

		segments = new List<BranchSegment> ();
		children = new List<Branch       > ();
	}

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
		Vector3 directionFront, float height
	) {
		return CreateNewBranch (treeScript, center, directionTop, directionFront, directionTop, directionFront, height);
	}

	public static Branch CreateNewBranch(
		TreeScript treeScript, 
		Vector3 center, 
		Vector3 directionTop, 
		Vector3 directionFront, 
		Vector3 newDirectionTop, 
		Vector3 newDirectionFront, 
		float height
	) {
		Vector3 newCenter = center + newDirectionTop * height;

		Branch newBranch = new Branch (treeScript, newDirectionTop, newDirectionFront, height);

		BranchSegment firstSegment  = new BranchSegment (treeScript, center   , directionTop   , directionFront   , treeScript.width, 90f);
		BranchSegment secondSegment = new BranchSegment (treeScript, newCenter, newDirectionTop, newDirectionFront, treeScript.width, 90f);

		List<int> triangles = BranchSegment.TriangulateSegments (firstSegment, secondSegment);

		newBranch.segments.Add (firstSegment);
		newBranch.segments.Add (secondSegment);

		treeScript.triangles.AddRange (triangles);

		return newBranch;
	}

	public void GenerateChildren() {
		if (children.Count == 0) {
			KeyValuePair<Vector3, Vector3> newDirections = RotateDirections (directionTop, directionFront, 0, 30);
			Branch child = CreateNewBranch (treeScript, segments [segments.Count - 1].Center, directionTop, directionFront, newDirections.Key, newDirections.Value, treeScript.height); 
			children.Add (child);

			newDirections = RotateDirections (directionTop, directionFront, 120, 30);
			child = CreateNewBranch (treeScript, segments [segments.Count - 1].Center, directionTop, directionFront, newDirections.Key, newDirections.Value, treeScript.height); 
			children.Add (child);

			newDirections = RotateDirections (directionTop, directionFront, 240, 30);
			child = CreateNewBranch (treeScript, segments [segments.Count - 1].Center, directionTop, directionFront, newDirections.Key, newDirections.Value, treeScript.height); 
			children.Add (child);

		}
		else {
			foreach (Branch child in children) {
				child.GenerateChildren ();
			}
		}
	}
}