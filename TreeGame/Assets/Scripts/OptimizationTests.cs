using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class OptimizationTests : MonoBehaviour {
	public int testToRun;
	public int        numberOfObjects;
	public GameObject prefab         ;
	public GameObject ball;
	public int verticesChange;
	public int totalVertices ;
	public int totalTriangles;

	void Awake() {
		if (testToRun == 1) {
			Test1 ();
		} 
		else {
			Test2 ();
		}
	}

	public void Test1() {
		Vector3 spawnPosition = new Vector3 ();
		int rows = 0;
		for (int i = 1; i <= Mathf.Pow(numberOfObjects, 3); i++) {
			GameObject obj = Instantiate (prefab, spawnPosition, prefab.transform.rotation) as GameObject;
			obj.name = "Cube " + i;
			obj.transform.SetParent (this.transform);
			MeshFilter mesh = obj.GetComponent<MeshFilter> ();

			List<Vector3> vertices  = new List<Vector3> ();
			List<int    > triangles = new List<int    > ();

			GenerateVertices (vertices, triangles, new Vector3());

			mesh.mesh.vertices  = vertices .ToArray ();
			mesh.mesh.triangles = triangles.ToArray ();
			mesh.mesh.RecalculateNormals ();

			spawnPosition = new Vector3 (spawnPosition.x, spawnPosition.y, spawnPosition.z + 2);
			if (i % numberOfObjects == 0) {
				spawnPosition = new Vector3 (spawnPosition.x + 2, spawnPosition.y, 0);
				rows++;
				if (rows % numberOfObjects == 0) {
					spawnPosition = new Vector3 (0, spawnPosition.y + 2, 0);
				}
			}
		}
	}

	public void Test2() {
		GameObject obj = Instantiate (prefab, new Vector3(), prefab.transform.rotation) as GameObject;
		obj.name = "Cube";
		obj.transform.SetParent (this.transform);
		MeshFilter   mesh     = obj.GetComponent<MeshFilter  > ();
		MeshCollider collider = obj.GetComponent<MeshCollider> ();
		List<Vector3> vertices  = new List<Vector3> ();
		List<int    > triangles = new List<int    > ();

		Vector3 spawnPosition = new Vector3 ();
		int cubeCount = 0;
		int rows      = 0;
		for (int i = 1; i <= Mathf.Pow(numberOfObjects, 3); i++) {
			GenerateVertices (vertices, triangles, spawnPosition);

			if (vertices.Count >= verticesChange) {
				mesh.mesh.vertices  = vertices .ToArray ();
				mesh.mesh.triangles = triangles.ToArray ();
				mesh.mesh.RecalculateNormals ();
				collider.sharedMesh = mesh.mesh;

				obj = Instantiate (prefab, new Vector3(), prefab.transform.rotation) as GameObject;
				obj.name = "Cube " + cubeCount;
				obj.transform.SetParent (this.transform);
				mesh     = obj.GetComponent<MeshFilter  > ();
				collider = obj.GetComponent<MeshCollider> ();
				Debug.Log (collider);
				vertices  = new List<Vector3> ();
				triangles = new List<int    > ();

				cubeCount++;
			}

			spawnPosition = new Vector3 (spawnPosition.x, spawnPosition.y, spawnPosition.z + 2);
			if (i % numberOfObjects == 0) {
				spawnPosition = new Vector3 (spawnPosition.x + 2, spawnPosition.y, 0);
				rows++;
				if (rows % numberOfObjects == 0) {
					spawnPosition = new Vector3 (0, spawnPosition.y + 2, 0);
				}
			}
		}

		mesh.mesh.vertices  = vertices .ToArray ();
		mesh.mesh.triangles = triangles.ToArray ();
		mesh.mesh.RecalculateNormals ();
		collider.sharedMesh = mesh.mesh;
	}

	void GenerateVertices(List<Vector3> vertices, List<int> triangles, Vector3 position) {
		Vector3 center = position;
		Vector3 pos = center + new Vector3 (0, 0, 1);
		// Generate bottom vertices
		for (int j = 0; j < 4; j++) {
			pos = UsefullMethods.RotateAroundPoint (pos, center, new Vector3(0, 90f, 0));
			vertices.Add (pos);
			totalVertices++;
		}

		// Generate top vertices
		center = center + new Vector3 (0, 1, 0);
		pos = center + new Vector3 (0, 0, 1);
		for (int j = 0; j < 4; j++) {
			pos = UsefullMethods.RotateAroundPoint (pos, center, new Vector3(0, 90f, 0));
			vertices.Add (pos);
			totalVertices++;
		}
			
		// Generate triangles
		int botIndex = vertices.Count - 8;
		int topIndex = 4;
		for (int i = 0; i < 4; i++) {
			int x1, x2, x3;
			x1 = botIndex +  i      % 4;
			x2 = botIndex + (i + 1) % 4;
			x3 = botIndex +  i + 4;

			triangles.Add (x1);
			triangles.Add (x2);
			triangles.Add (x3);

			x1 = botIndex +  i + 4;
			x2 = botIndex + (i + 1) % 4;
			x3 = botIndex + (i + 1) % 4 + 4;

			triangles.Add (x1);
			triangles.Add (x2);
			triangles.Add (x3);
			totalTriangles += 2;
		}

		// Top Triangles
		triangles.Add (botIndex + 4);
		triangles.Add (botIndex + 5);
		triangles.Add (botIndex + 6);

		triangles.Add (botIndex + 4);
		triangles.Add (botIndex + 6);
		triangles.Add (botIndex + 7);
		totalTriangles += 2;

		// Top Triangles
		triangles.Add (botIndex + 2);
		triangles.Add (botIndex + 1);
		triangles.Add (botIndex + 0);

		triangles.Add (botIndex + 3);
		triangles.Add (botIndex + 2);
		triangles.Add (botIndex + 0);
		totalTriangles += 2;
	}
}