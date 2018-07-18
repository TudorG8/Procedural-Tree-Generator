using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TreeGenerator {
	public class TreeScript : MonoBehaviour {
		// Imports
		public TextureGenerator textureGenerator;
		[SerializeField] List<MeshFilter> meshFilters;
		[SerializeField] int verticeForChange = 64000;
		[SerializeField] MeshRenderer meshRenderer;
		[SerializeField] GameObject testPrefab ;
		[SerializeField] GameObject filterParent;
		[SerializeField] GameObject recycleParent;
		[SerializeField] Material material;

		// Game Settings
		[SerializeField] int verticeCount;
		[SerializeField] int sides; // How many sides the branches will have
		[SerializeField] int seed;
		[SerializeField] float width ;
		[SerializeField] float height;
		[SerializeField] float growth = 1; 
		[SerializeField] int minimumHeight; // How many sides the branches will have
		[SerializeField] RandomChanceValues childrenChance;
		[SerializeField] MinMaxInt angleChance;
		[SerializeField] MinMaxFloat scaleChance;
		[SerializeField] Gradient colorGradient;

		[SerializeField] System.Random random;
		[SerializeField] MeshData meshData;


		[SerializeField] float stageToSetTo;
		[SerializeField] int totalStages;

		public int Sides {
			get { return sides; }
		}

		public float Width {
			get { return width; }
		}

		public float Height {
			get { return height; }
		}

		public RandomChanceValues ChildrenChance {
			get { return childrenChance; }
		}

		public MinMaxInt AngleChance {
			get { return angleChance; }
		}

		Branch rootBranch;

		void OnValidate() {
			childrenChance.OnValidate ();
		}

		public void Randomize() {
			seed = Random.Range (0, 10000);

			Generate ();
		}

		public void GetCurrentGrowthPercentage() {
			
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

			SetToStage (growth);
		}

		public void SetToStage(float stage) {
			growth = stage;
			stage = stage * totalStages;
			List<Branch> currentSet = new List<Branch> ();
			currentSet.Add (rootBranch);

			List<MeshData> newMeshDatas = new List<MeshData> ();
			newMeshDatas.Add (new MeshData ());

			float growthPercentage = stage / totalStages;
			int stageInt = (int) stage;
			float remainder = stage - stageInt;
			int stagesCreated = 0;
			List<List<Vector3>> newVertices = new List<List<Vector3>> ();
			List<List<Vector2>> newUvs      = new List<List<Vector2>> ();
			List<BranchSegment> currentSegments  = new List<BranchSegment> ();
			List<BranchSegment> previousSegments = new List<BranchSegment> ();
			List<BranchSegment> segmentsForEnd   = new List<BranchSegment> ();
			List<int> segmentsForEndIndex = new List<int> ();
			int currentMeshDataIndex = 0;
			int offset = 0;

			while (currentSet.Count != 0 && stagesCreated < stageInt) {
				List<Branch> newSet = new List<Branch> ();

				foreach(Branch branch in currentSet) {
					
					if (newMeshDatas [currentMeshDataIndex].verticeList.Count > verticeForChange) {
						offset += newMeshDatas [currentMeshDataIndex].verticeList.Count;
						currentMeshDataIndex++;
						newMeshDatas.Add (new MeshData ());
					}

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
							newMeshDatas[currentMeshDataIndex].verticeList.Add (meshData.verticeList [point]);
							newMeshDatas[currentMeshDataIndex].uvsList    .Add (meshData.uvsList     [point]);
						}

						if(i != branch.segments.Count - 1 && segmentsToInclude > 1) {
							for (int j = 0; j < branch.triangles[i].Count; j++) {
								newMeshDatas[currentMeshDataIndex].triangleList.Add(branch.triangles [i][j].SubtractAndMakeNewTriangle(offset));
							}
						}
					}

					if(stagesCreated == (stageInt - 1)) {
						BranchSegment lastSegment    = branch.segments[segmentsToInclude - 1];
						BranchSegment currentSegment = branch.segments[segmentsToInclude    ];
						float distance = Vector3.Distance (currentSegment.Center, lastSegment.Center);

						BranchSegment tempSegment = new BranchSegment (this);
						int[] indexes = new int[lastSegment.Points.Length];
						for (int i = 0; i < lastSegment.Points.Length; i++) {
							indexes[i] = newMeshDatas[currentMeshDataIndex].verticeList.Count - 1 - (lastSegment.Points.Length - 1 - i);
						}
						tempSegment.Points = indexes;

						BranchSegment tempSegment2 = new BranchSegment (this);
						tempSegment2.Direction = currentSegment.Direction;
						tempSegment2.Center = currentSegment.Center - currentSegment.Direction * distance * (1 - remainder);

						newVertices.Add (new List<Vector3> ());
						newUvs     .Add (new List<Vector2> ());

						for (int i = 0; i < currentSegment.Points.Length; i++) {
							Vector3 vertex = meshData.verticeList [currentSegment.Points [i]];
							Vector3 direction = (vertex - currentSegment.Center).normalized;
							vertex = currentSegment.Center + direction  * (width / 2) * growthPercentage * currentSegment.Scale.x;

							vertex -= currentSegment.Direction * distance * (1 - remainder);

							newVertices[newVertices.Count - 1].Add (vertex);
							newUvs     [newUvs     .Count - 1].Add (meshData.uvsList [currentSegment.Points [i]]);
						}

						previousSegments.Add (tempSegment);
						currentSegments.Add (tempSegment2);
					}
					else if (branch.children.Count == 0 && false) {
						segmentsForEnd.Add (branch.segments [branch.segments.Count - 1]);
						segmentsForEndIndex.Add (currentMeshDataIndex);
					}
				}

				currentSet = newSet;

				stagesCreated++;
			}

			// Modify the last branch to match the given percentage

			if (newVertices.Count != 0) {
				for(int i = 0; i < newVertices.Count; i++) {
					List<Vector3> vertexSubList  = newVertices [i];
					List<Vector2> uvSubList      = newUvs      [i];
					BranchSegment currentSegment = currentSegments  [i];
					BranchSegment lastSegment    = previousSegments [i];

					int[] verticeIndexes = new int[vertexSubList.Count];
					for(int j = 0; j < vertexSubList.Count; j++)  {
						newMeshDatas[currentMeshDataIndex].verticeList.Add (vertexSubList [j]);
						newMeshDatas[currentMeshDataIndex].uvsList    .Add (uvSubList     [j]);
						verticeIndexes [j] = newMeshDatas[currentMeshDataIndex].verticeList.Count - 1;
					}
					BranchSegment newSegment = new BranchSegment (this);
					newSegment.Points    = verticeIndexes;
					newSegment.Center    = currentSegment.Center;
					newSegment.Direction = currentSegment.Direction;

					List<Triangle> newTriangles = BranchSegment.TriangulateSegments (lastSegment, newSegment);
					newMeshDatas[currentMeshDataIndex].triangleList.AddRange (newTriangles);

					segmentsForEnd.Add (newSegment);
					segmentsForEndIndex.Add (currentMeshDataIndex);
				}
			}

			// Triangulate the end of all branches

			//Debug.Log ("hm" + currentMeshDataIndex + " " + segmentsForEnd.Count);
			for (int i = 0; i < segmentsForEnd.Count; i++) {
				MeshData endOfBranch = BranchSegment.TriangulateSegment (newMeshDatas[currentMeshDataIndex], newMeshDatas[segmentsForEndIndex[i]], segmentsForEnd[i], 0.1f, 0);

				if (newMeshDatas [currentMeshDataIndex].verticeList.Count > verticeForChange) {
					Debug.Log ("yes");
					offset += newMeshDatas [currentMeshDataIndex].verticeList.Count;
					currentMeshDataIndex++;
					newMeshDatas.Add (new MeshData ());
				}
			}

			// Delete the current mesh filters
			while(filterParent.transform.childCount != 0) {
				filterParent.transform.GetChild(0).SetParent (recycleParent.transform);
			}

			meshFilters.Clear ();
			// Convert the meshDatas to meshFilters

			for (int i = 0; i < newMeshDatas.Count; i++) {
				GameObject filterObj = Instantiate (testPrefab) as GameObject;
				filterObj.transform.SetParent (filterParent.transform, false);
				//filterObj.transform.localPosition = new Vector3 ();

				meshFilters.Add(filterObj.GetComponent<MeshFilter> ());
				meshFilters [i].sharedMesh = newMeshDatas[i].ToMesh ();
				MeshRenderer renderer = filterObj.GetComponent<MeshRenderer> ();
				Material material = new Material (material);
				material.mainTexture = textureGenerator.GenerateTexture (textureGenerator.GenerateColorPallete (colorGradient));
				renderer.sharedMaterial = material;
			}
		}
	}
} 