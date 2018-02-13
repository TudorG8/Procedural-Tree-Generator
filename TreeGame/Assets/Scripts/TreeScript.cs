using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeScript : MonoBehaviour {
	[SerializeField] MeshFilter   meshFilter  ;
	[SerializeField] MeshRenderer meshRenderer;
	[SerializeField] public GameObject   testPrefab  ;

	[SerializeField] public int sides  ;
	[SerializeField] float branchWidth ;
	[SerializeField] float branchHeight;
	[SerializeField] public float initialWidth ;
	[SerializeField] public float initialHeight;
	[SerializeField] public float percentageEnd;

	[SerializeField] Branch branch;

	public List<Vector3> vertices  = new List<Vector3>();
	public List<int    > triangles = new List<int    >();
	void Awake() {
		GenerateInitialBranch ();
	}

	void Update() {
		branch.GrowHeight (0.1f);
		SetMesh (vertices, triangles);
	}

	public void GenerateInitialBranch () {
		branch = new Branch (this);
		branch.treeScript = this;
		Vector3 angles = new Vector3(0, 360 / sides, 0);
		Vector3 center = new Vector3 ();
		Vector3 position = center + new Vector3 (0, 0, initialWidth);
		BranchFragment segment = new BranchFragment (this, center, sides);
		for (int i = 0; i < sides; i++) {
			position = UsefullMethods.RotateAroundPoint (position, center, angles);
			vertices.Add (position);
			segment.Points [i] = i;
		}
		branch.segments.Add (segment);
		branch.CreateNewSegment ();
		branch.TriangulateLastTwoSegments ();

		SetMesh (vertices, triangles);
	}

	public void SetMesh(List<Vector3> vertices, List<int> triangles) {
		this.meshFilter.mesh.vertices  = vertices .ToArray();
		this.meshFilter.mesh.triangles = triangles.ToArray();
		this.meshFilter.mesh.RecalculateNormals ();
	}
}
