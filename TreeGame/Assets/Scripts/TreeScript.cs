using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeScript : MonoBehaviour {
	[SerializeField] MeshFilter   meshFilter  ;
	[SerializeField] MeshRenderer meshRenderer;
	[SerializeField] GameObject   testPrefab  ;

	[SerializeField] public int sides  ;
	[SerializeField] float branchWidth ;
	[SerializeField] float branchHeight;
	[SerializeField] public float initialWidth ;
	[SerializeField] public float initialHeight;
	[SerializeField] public float percentageEnd;

	[SerializeField] Branch branch;

	public List<Vector3> vertices  = new List<Vector3>();
	public List<int    > triangles = new List<int    >();

	public int latestIndex;

	void Awake() {
		GenerateInitialBranch ();
	}

	public void GenerateInitialBranch () {
		branch = new Branch ();
		branch.treeScript = this;
		branch.centerBottom = transform.position;

		Vector3 angles = new Vector3(0, 360 / sides, 0);
		Vector3 newPosition = branch.centerBottom + new Vector3 (0, 0, initialWidth / 2);

		// Generate bottom vertices
		for (int i = 0; i < sides; i++) {
			newPosition = UsefullMethods.RotateAroundPoint (newPosition, branch.centerBottom, angles);
			vertices.Add (newPosition);
			branch.verticeIndexes.Add (i);
		}

		// Generate top vertices
		branch.centerTop = branch.centerBottom + new Vector3 (0, initialHeight, 0);
		newPosition = branch.centerTop + new Vector3 (0, 0, initialWidth * percentageEnd);
		for (int i = 0; i < sides; i++) {
			newPosition = UsefullMethods.RotateAroundPoint (newPosition, branch.centerTop, angles);
			vertices.Add (newPosition);
			branch.verticeIndexes.Add (i + sides);
		}

		// Generate triangles
		int topIndex = sides;
		for (int i = 0; i < sides; i++) {
			int x1, x2, x3;
			x1 = i % sides;
			x2 = (i + 1) % sides;
			x3 = i + topIndex;

			triangles.Add (x1);
			triangles.Add (x2);
			triangles.Add (x3);

			x1 = i + topIndex;
			x2 = (i + 1) % sides;
			x3 = (i + topIndex + 1) % sides + sides;

			triangles.Add (x1);
			triangles.Add (x2);
			triangles.Add (x3);
		}

		latestIndex = sides * 2 - 1;
		SetMesh (vertices, triangles);
	}

	public void SetMesh(List<Vector3> vertices, List<int> triangles) {
		this.meshFilter.mesh.vertices  = vertices .ToArray();
		this.meshFilter.mesh.triangles = triangles.ToArray();
		this.meshFilter.mesh.RecalculateNormals ();
	}

	public void CreateChildren() {
		Branch b = branch;
		while (b != null) {
			if (b.childBranch == null) {
				break;
			}
			b = b.childBranch;
		}
		b.CreateBranch ();
		foreach (int i in b.childBranch.verticeIndexes) {
			Debug.Log (i);
		}
	}

	public void GrowHeight() {
		StartCoroutine (GrowRoutine ());
	}

	public void GrowWidth() {
		StartCoroutine (GrowWidthRoutine ());
	}

	IEnumerator GrowRoutine() {
		float timePassed = 0.0f;
		while (timePassed < 1.0f) {
			timePassed += Time.deltaTime;
			Branch b = branch;
			while (b != null) {
				if (b.childBranch == null) {
					break;
				}
				b = b.childBranch;
			}
			vertices = b.GrowHeight (vertices, branchHeight);
			SetMesh (vertices, triangles);
			yield return new WaitForEndOfFrame ();
		}
		Debug.Log ("finished height");
	}

	IEnumerator GrowWidthRoutine() {
		float timePassed = 0.0f;
		while (timePassed < 1.0f) {
			timePassed += Time.deltaTime;
			int count = 0;
			Branch b = branch;
			while (b != null) {
				vertices = b.GrowWidth (vertices, new Vector3 (), branchWidth);
				b = b.childBranch;
				count++;
				SetMesh (vertices, triangles);
			}
			SetMesh (vertices, triangles);
			yield return new WaitForEndOfFrame ();
		}
		Debug.Log ("finished width");
	}

	public void TestGrowth() {
		StartCoroutine (Test ());
	}
	IEnumerator Test() {
		while (true) {
			yield return StartCoroutine (GrowRoutine ());
			CreateChildren ();
			yield return StartCoroutine (GrowWidthRoutine ());
		}
	}
}
