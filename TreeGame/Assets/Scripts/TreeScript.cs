using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeScript : MonoBehaviour {
	[SerializeField] public MeshFilter   meshFilter  ;
	[SerializeField] public MeshRenderer meshRenderer;
	[SerializeField] public GameObject   testPrefab  ;

	[SerializeField] public bool  reachedMaxVertices;
	[SerializeField] public int   verticeCount      ;
	[SerializeField] public bool  automatic    ; // Tick this to allow the tree to grow automatically
	[SerializeField] public int   sides        ; // How many sides the branches will have
	[SerializeField] public int   segments     ; // How many segments each branch will have
	[SerializeField] public float branchWidth  ; 
	[SerializeField] public float branchHeight ; // Maximum height a branch can reach
	[SerializeField] public float initialWidth ;
	[SerializeField] public float initialHeight;
	[SerializeField] public float heightGrowth ; // How much a branch grows in height per second
	[SerializeField] public float widthGrowth  ; // How much a branch grows in width per second
	[SerializeField] public float percentageEnd;

	Branch branch;

	public List<Vector3> vertices  = new List<Vector3>();
	public List<int    > triangles = new List<int    >();
	public List<Color  > colors    = new List<Color  >();

	public MinMaxInt childrenChance;
	public MinMaxInt angleChance;
	public Gradient  colorGradient;
	public int chanceSegmentSpawns;
	public float maxWidth;
	public int verticeTest;
	public int minimumHeight;
	public int currentHeight;


	public float GetDistanceBetweenSegments() {
		return branchHeight / segments;
	}

	public float GetSegmentGrowthRate() {
		return heightGrowth / segments;
	}

	public bool IsBranchRoot(Branch branch) {
		return this.branch == branch;
	}

	void Awake() {
		GenerateInitialBranch ();
		//childrenChance.TestValues();
		//automatic = false;
	}

	void Update() {
		if (automatic) {
			Step ();
			verticeCount = vertices.Count;
			if (verticeCount > verticeTest)
				reachedMaxVertices = true;
		}
	}

	public void Step() {
		if (!reachedMaxVertices) {
			branch.GrowHeight ();
			branch.GrowWidth ();
			branch.SetColors ();
			SetMesh (vertices, triangles, colors);
		}
	}

	public void GenerateInitialBranch () {
		branch = new Branch (this);
		branch.partOfTheOriginalBranch = true;
		Vector3 angles = new Vector3(0, 360 / sides, 0);
		Vector3 center = new Vector3 ();
		Vector3 position = center + new Vector3 (0, 0, initialWidth);
		BranchFragment segment = new BranchFragment (this, center, Vector3.up, sides);
		for (int i = 0; i < sides; i++) {
			position = UsefullMethods.RotateAroundPoint (position, center, angles);
			vertices.Add (position);
			colors  .Add (Color.white);
			segment.Points [i] = i;
			segment.Colors [i] = i;
		}
		branch.segments.Add (segment);
		branch.CreateNewSegment (Vector3.up, 0f);
		branch.TriangulateLastTwoSegments ();

		SetMesh (vertices, triangles, colors);

		currentHeight = 1;
	}

	public void SetMesh(List<Vector3> vertices, List<int> triangles, List<Color> colors) {
		this.meshFilter.mesh.vertices  = vertices .ToArray ();
		this.meshFilter.mesh.triangles = triangles.ToArray ();
		this.meshFilter.mesh.colors    = colors   .ToArray ();
		this.meshFilter.mesh.RecalculateNormals ();
	}
}