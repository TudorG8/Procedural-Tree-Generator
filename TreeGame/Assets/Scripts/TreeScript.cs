using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeScript : MonoBehaviour {
	// Imports
	public TextureGenerator textureGenerator;
	[SerializeField] MeshFilter   meshFilter  ;
	[SerializeField] MeshRenderer meshRenderer;
	[SerializeField] public GameObject testPrefab ;
	[SerializeField] public GameObject testPrefab2;
	public Material meshMaterial;

	// Game Settings
	[SerializeField] public int   verticeCount      ;
	[SerializeField] public bool  automatic    ; // Tick this to allow the tree to grow automatically
	[SerializeField] public int   sides        ; // How many sides the branches will have
	public int seed;
	[SerializeField] public RandomChanceValues childrenChance;
	[SerializeField] public MinMaxInt angleChance;
	[SerializeField] public MinMaxFloat scaleChance;
	[SerializeField] public Gradient colorGradient;
	[SerializeField] public GameObject leaf;

	public System.Random random;

	public MeshData meshData;

	public int stageToSetTo;
	public int totalStages;
	// Tree Settings
	public float width ;
	public float height;

	Branch rootBranch;

	void OnValidate() {
		childrenChance.OnValidate ();
	}

	public void Randomize() {
		seed = Random.Range (0, 10000);

		Generate ();
	}
		
	public void Generate() {
		random = new System.Random (seed);

		this.meshData = new MeshData ();

		rootBranch = Branch.CreateNewBranch (this, new Vector3 (), Vector3.up, Vector3.right);
		List<Branch> currentSet = new List<Branch> ();
		currentSet.Add (rootBranch);

		totalStages = 0;
		while (currentSet.Count != 0) {
			List<Branch> newSet = new List<Branch> ();
			foreach (Branch branch in currentSet) {
				newSet.AddRange (branch.GenerateChildren (random));
			}
			currentSet = newSet;

			totalStages++;
		}

		Material material = new Material (meshMaterial);
		material.mainTexture = textureGenerator.GenerateTexture (textureGenerator.GenerateColorPallete (colorGradient));
		this.meshRenderer.sharedMaterial = material;

		SetToStage (1);
	}

	void Awake() {
		Generate ();
	}
		

	public void SetToStage(float stage) {
		stage = stage * totalStages;
		List<Branch> currentSet = new List<Branch> ();
		currentSet.Add (rootBranch);

		MeshData newMeshData = new MeshData ();

		float growthPercentage = stage / totalStages;
		int stageInt = (int) stage;
		float remainder = stage - stageInt;
		int stagesCreated = 0;
		List<List<Vector3>> newVertices = new List<List<Vector3>> ();
		List<List<Vector2>> newUvs      = new List<List<Vector2>> ();
		List<BranchSegment> currentSegments  = new List<BranchSegment> ();
		List<BranchSegment> previousSegments = new List<BranchSegment> ();
		List<BranchSegment> segmentsForEnd = new List<BranchSegment> ();
		while (currentSet.Count != 0 && stagesCreated < stageInt) {
			List<Branch> newSet = new List<Branch> ();

			foreach(Branch branch in currentSet) {
				newSet.AddRange (branch.children); 

				// Need to calculate how many segments to include
				int segmentsToInclude = 
					(stagesCreated == (stageInt - 1)) ?
					(int)Mathf.Clamp (branch.segments.Count * remainder, 1f, branch.segments.Count) : 
					branch.segments.Count;

				for(int i = 0; i < segmentsToInclude; i++) {
					BranchSegment segment = branch.segments [i];

					segment.SetWidth (segment.Scale.x * (width / 2) * growthPercentage);

					foreach (int point in segment.Points) {
						newMeshData.verticeList.Add (meshData.verticeList [point]);
						newMeshData.uvsList    .Add (meshData.uvsList     [point]);
					}

					if(i != branch.segments.Count - 1 && segmentsToInclude > 1)
						newMeshData.triangleList.AddRange (branch.triangles [i]);
				}
				if(stagesCreated == (stageInt - 1)) {
					BranchSegment lastSegment    = branch.segments[segmentsToInclude - 1];
					BranchSegment currentSegment = branch.segments[segmentsToInclude    ];

					BranchSegment tempSegment = new BranchSegment (this);
					int[] indexes = new int[lastSegment.Points.Length];
					for (int i = 0; i < lastSegment.Points.Length; i++) {
						indexes[i] = newMeshData.verticeList.Count - 1 - (lastSegment.Points.Length - 1 - i);
					}
					tempSegment.Points = indexes;

					float distance = Vector3.Distance (currentSegment.Center, lastSegment.Center);
					BranchSegment tempSegment2 = new BranchSegment (this);
					tempSegment2.Direction = currentSegment.Direction;
					tempSegment2.Center = currentSegment.Center - currentSegment.Direction * distance * (1 - remainder);
					newVertices.Add (new List<Vector3> ());
					newUvs     .Add (new List<Vector2> ());
					List<int> vertexIndexes = new List<int> ();
					for (int i = 0; i < currentSegment.Points.Length; i++) {
						Vector3 vertex = meshData.verticeList [currentSegment.Points [i]];
						Vector3 direction = (vertex - currentSegment.Center).normalized;
						//Debug.Log ("Between " + currentSegment.Scale.x + " and " + lastSegment.Scale.x + " remainder " + remainder + "% " + GetPercentageOfTheWay(remainder, currentSegment.Scale.x, lastSegment.Scale.x));
						//vertex = currentSegment.Center + direction  * (width / 2) * growthPercentage * GetPercentageOfTheWay(remainder, currentSegment.Scale.x * (width / 2) * growthPercentage, lastSegment.Scale.x);
						vertex = currentSegment.Center + direction  * (width / 2) * growthPercentage * currentSegment.Scale.x;

						vertex -= currentSegment.Direction * distance * (1 - remainder);

						newVertices[newVertices.Count - 1].Add (vertex);
						newUvs     [newUvs     .Count - 1].Add (meshData.uvsList [currentSegment.Points [i]]);
					}

					previousSegments.Add (tempSegment);
					currentSegments.Add (tempSegment2);
				}
				else if (branch.children.Count == 0) {
					segmentsForEnd.Add (branch.segments [branch.segments.Count - 1]);
				}
			}

			currentSet = newSet;

			stagesCreated++;
		}

		if (newVertices.Count != 0) {
			for(int i = 0; i < newVertices.Count; i++) {
				List<Vector3> vertexSubList  = newVertices [i];
				List<Vector2> uvSubList      = newUvs      [i];
				BranchSegment currentSegment = currentSegments  [i];
				BranchSegment lastSegment    = previousSegments [i];

				int[] verticeIndexes = new int[vertexSubList.Count];
				for(int j = 0; j < vertexSubList.Count; j++)  {
					Vector3 vertex = vertexSubList [j];
					Vector2 uv     = uvSubList     [j];
					newMeshData.verticeList.Add (vertex);
					newMeshData.uvsList    .Add (uv    );
					verticeIndexes [j] = newMeshData.verticeList.Count - 1;

				}
				BranchSegment newSegment = new BranchSegment (this);
				newSegment.Points    = verticeIndexes;
				newSegment.Center    = currentSegment.Center;
				newSegment.Direction = currentSegment.Direction;

				List<Triangle> newTriangles = BranchSegment.TriangulateSegments (lastSegment, newSegment);
				newMeshData.triangleList.AddRange (newTriangles);

				segmentsForEnd.Add (newSegment);
			}
		}

		for (int i = 0; i < segmentsForEnd.Count; i++) {
			MeshData endOfBranch = BranchSegment.TriangulateSegment (segmentsForEnd[i], newMeshData.verticeList.Count, 0.1f);
			newMeshData.verticeList .Add (endOfBranch.verticeList [0]);
			newMeshData.uvsList     .Add (meshData.uvsList [segmentsForEnd[i].Points [0]]);
			newMeshData.triangleList.AddRange (endOfBranch.triangleList);
		}


		this.meshFilter  .sharedMesh = newMeshData.ToMesh ();
	}

	private float GetPercentageOfTheWay(float percentage, float min, float max) {
		return (max - min) * percentage + min; 
	}
}