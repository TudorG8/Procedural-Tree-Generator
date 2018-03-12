using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeScript : MonoBehaviour {
	// Imports
	[SerializeField] MeshFilter   meshFilter  ;
	[SerializeField] MeshRenderer meshRenderer;
	[SerializeField] public GameObject testPrefab ;
	[SerializeField] public GameObject testPrefab2;

	// Game Settings
	[SerializeField] public bool  reachedMaxVertices;
	[SerializeField] public int   verticeCount      ;
	[SerializeField] public bool  automatic    ; // Tick this to allow the tree to grow automatically
	[SerializeField] public int   sides        ; // How many sides the branches will have
	[SerializeField] public int   segments     ; // How many segments each branch will have

	// Tree Settings
	[SerializeField] public float heightGrowth ; // How much a branch grows in height per second
	[SerializeField] public float widthGrowth  ; // How much a branch grows in width per second
	[SerializeField] public float initialWidth ; // The initial width any branch will start at
	[SerializeField] public float baseWidth    ; // The width of the first segment
	[SerializeField] public float branchHeight ; // Maximum height a branch can reach

	Branch branch;

	[HideInInspector] public List<Vector3> vertices  = new List<Vector3>();
	[HideInInspector] public List<int    > triangles = new List<int    >();
	[HideInInspector] public List<Color  > colors    = new List<Color  >();

	public RandomChanceValues randomTest;
	public RandomChanceValues randomTest2;
	public RandomChanceValues randomTest3;
	public MinMaxInt childrenChance;
	public MinMaxInt angleChance;
	public Gradient  colorGradient;
	public int chanceSegmentSpawns;
	public int chanceSegmentSpawnsOnOriginalBranch;
	public float maxWidth;
	public int verticeTest;
	public int minimumHeight;
	public int currentHeight;

	void OnValidate() {
		randomTest .OnValidate ();
		randomTest2.OnValidate ();
		randomTest3.OnValidate ();
	}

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

	}

	void Update() {
		if (automatic) {
			if (!reachedMaxVertices) {
				Step ();
			}
			verticeCount = vertices.Count;
			if (verticeCount > verticeTest)
				reachedMaxVertices = true;
		}
	}
		
	public void GenerateInitialBranch () {
		branch = new Branch (this, true);
		branch.perpendicular = Vector3.right;
		Vector3 center = new Vector3 ();
		Vector3 rotation = Vector3.up;
		Vector3 angles = Quaternion.AngleAxis (360 / sides, rotation).eulerAngles;
		branch.CreateSegment (center, rotation, angles, baseWidth);
		branch.CreateNewSegment (Vector3.up, 0f);
		branch.TriangulateLastTwoSegments ();

		currentHeight = 1;

		CalculateMesh ();
	}

	public void Step() {
		branch.GrowHeight      ();
		//branch.GrowWidth       ();
		branch.CalculateColors ();
		CalculateMesh ();
	}

	public void CalculateMesh () {
		this.meshFilter.mesh.vertices  = vertices .ToArray ();
		this.meshFilter.mesh.triangles = triangles.ToArray ();
		this.meshFilter.mesh.colors    = colors   .ToArray ();
		this.meshFilter.mesh.RecalculateNormals ();
	}
}