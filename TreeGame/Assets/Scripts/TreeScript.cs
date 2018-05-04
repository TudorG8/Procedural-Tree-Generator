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
	[SerializeField] public int   verticeCount      ;
	[SerializeField] public bool  automatic    ; // Tick this to allow the tree to grow automatically
	[SerializeField] public int   sides        ; // How many sides the branches will have

	// Tree Settings
	public float width ;
	public float height;

	Branch rootBranch;

	[HideInInspector] public List<Vector3> vertices  = new List<Vector3>();
	[HideInInspector] public List<int    > triangles = new List<int    >();
	[HideInInspector] public List<Color  > colors    = new List<Color  >();

	void Awake() {
		rootBranch = Branch.CreateNewBranch (this, new Vector3 (), Vector3.up, Vector3.right, height);
		CalculateMesh ();
	}

	public void GenerateNewSetOfChildren() {
		rootBranch.GenerateChildren ();
		CalculateMesh ();
	}

	public void CalculateMesh () {
		this.meshFilter.mesh.vertices  = vertices .ToArray ();
		this.meshFilter.mesh.triangles = triangles.ToArray ();
		this.meshFilter.mesh.colors    = colors   .ToArray ();
		//this.meshFilter.mesh.RecalculateNormals ();
		verticeCount = vertices.Count;
	}
}