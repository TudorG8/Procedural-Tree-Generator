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
		[SerializeField] Material materialToUse;

		// Game Settings
		[SerializeField] int verticeCount;
		[SerializeField] int sides; // How many sides the branches will have
		[SerializeField] int seed;
		[SerializeField] float width ;
		[SerializeField] float height;
		[SerializeField] int minimumHeight; // How many sides the branches will have
		[SerializeField] RandomChanceValues childrenChance;
		[SerializeField] MinMaxInt angleChance;
		[SerializeField] MinMaxFloat scaleChance;
		[SerializeField] Gradient colorGradient;

		[SerializeField] System.Random randomData;
		[SerializeField] List<MeshData> meshDatas; // The generated mesh data, split so that the vertice limit is under the cap


		[SerializeField] public float stageToSetTo;
		[SerializeField] int totalStages;
		[SerializeField] int estimatedVerticesPerNewBranch;

		public int Sides {
			get { return sides; }
			set { sides = value; }
		}

		public float Width {
			get { return width; }
			set { width = value; }
		}

		public float Height {
			get { return height; }
			set { height = value; }
		}

		public int MinimumHeight {
			get { return minimumHeight; }
			set { minimumHeight = value; }
		}

		public RandomChanceValues ChildrenChance {
			get { return childrenChance; }
		}

		public MinMaxInt AngleChance {
			get { return angleChance; }
		}

		public MinMaxFloat ScaleChance {
			get { return scaleChance; }
		}

		public System.Random RandomData {
			get { return randomData; }
		}

		public List<MeshData> MeshData {
			get { return meshDatas; }
		}

		public Gradient ColorGradient {
			get { return colorGradient; }
		}

		public MeshData CurrentMeshData {
			get { return meshDatas [meshDatas.Count - 1]; }
		}

		public int EstimatedVerticesPerNewBranch {
			get { return estimatedVerticesPerNewBranch; }
		}

		Branch rootBranch;

		void OnValidate() {
			childrenChance.OnValidate ();
		}

		public void Randomize() {
			seed = Random.Range (0, 10000);

			Generate ();
		}

		public bool CheckForNewFilter(int newVerticeCount) {
			if (meshDatas [meshDatas.Count - 1].verticeList.Count + estimatedVerticesPerNewBranch > verticeCount) {
				if (meshDatas.Count > meshFilters.Count) {
					GameObject filterObj = Instantiate (testPrefab) as GameObject;
					filterObj.transform.SetParent (filterParent.transform, false);
					meshFilters.Add(filterObj.GetComponent<MeshFilter> ());
					MeshRenderer renderer = filterObj.GetComponent<MeshRenderer> ();
					Material material = new Material (materialToUse);
					material.mainTexture = textureGenerator.GenerateTexture (textureGenerator.GenerateColorPallete (colorGradient));
					renderer.sharedMaterial = material;
				}
				return true;
			}
			return false;
		}
			
		public void Generate() {
			estimatedVerticesPerNewBranch = sides * 2 * 3; // Sides * flat shading * number of segments
				
			randomData = new System.Random (seed);

			meshDatas = new List<MeshData> ();

			rootBranch = Branch.CreateNewBranch (this, new Vector3 (), Vector3.up, Vector3.right, 1f);

			List<Branch> currentSet = new List<Branch> ();
			currentSet.Add (rootBranch);

			totalStages = 0;
			while (currentSet.Count != 0) {
				List<Branch> newSet = new List<Branch> ();
				foreach (Branch branch in currentSet) {
					newSet.AddRange (branch.GenerateChildren (randomData, 1f));
				}
				currentSet = newSet;

				totalStages++;
			}

			SetToPercentage (1f);
		}

		public void SetToPercentage(float percentage) {
			SetToStage (percentage * totalStages);
		}

		public void SetToStage(float stage) {
			float growthPercentage = stage / totalStages;
			int stagesCreated = 0;
			int currentMeshDataIndex = 0;
			List<Branch> currentSet = new List<Branch> (); // Holds the current branches. Children of branches get added as they are processed.
			List<Branch> lastSetOfBranches = new List<Branch> (); // Holds the latest processed branches. Resets when the currentMeshDataIndex changes.
			List<BranchSegment> segmentsToTriangulize = new List<BranchSegment> (); // Holds all segments that must be triangulized.
			List<MeshData> newMeshDatas = new List<MeshData> (); // Holds the new mesh datas

			currentSet.Add (rootBranch);
			newMeshDatas.Add (new MeshData ());
			while (currentSet.Count != 0 && stagesCreated < (int)stage) {
				foreach(Branch branch in currentSet) {
					// Once this happens, we know that we can include a whole mesh filter without checking what to include
					if (branch.FilterIndex > currentMeshDataIndex) {
						newMeshDatas [currentMeshDataIndex] = meshDatas [currentMeshDataIndex];
						newMeshDatas.Add (new MeshData ());
						currentMeshDataIndex++;
						lastSetOfBranches.Clear ();
					}

					lastSetOfBranches.Add (branch);
					currentSet.AddRange (branch.children); 

					// Found a segment that needs to be triangulized
					if (stagesCreated == ((int)stage - 1) && branch.children.Count != 0) {
						BranchSegment previousSegment = branch.segments [branch.segments.Count - 1];
						BranchSegment currentSegment  = branch.segments [branch.segments.Count];

						currentSegment.SetWidth ((width / 2) * growthPercentage * currentSegment.Scale.x);

						segmentsToTriangulize.Add (currentSegment);
					} 	
				}
				stagesCreated++;
			}

			// Add the last set of branches. We are assured at this point that there will be less than <verticeCount> points
			for (int i = 0; i < lastSetOfBranches.Count; i++) {
				Branch branch = lastSetOfBranches [i];
				for (int j = 0; j < branch.segments.Count; j++) {
					BranchSegment segment = branch.segments [j];

					for (int h = 0; h < segment.Points.Length; h++) {
						newMeshDatas[currentMeshDataIndex].verticeList.Add(meshDatas[currentMeshDataIndex].verticeList[segment.Points[h]]);
						newMeshDatas[currentMeshDataIndex].uvsList    .Add(meshDatas[currentMeshDataIndex].uvsList    [segment.Points[h]]);
					}
					// Triangles are between 2 segments and as such will be 1 less set than segments
					if (j != branch.segments.Count - 1) {
						newMeshDatas [currentMeshDataIndex].triangleList.AddRange (branch.triangles [j]);
					}
				}	
			}

			/*
			// Triangulate the end of all branches
			int verticesPerNewSegment = sides * 2;
			for (int i = 0; i < segmentsToTriangulize.Count; i++) {
				Vector3 newCenter = segmentsToTriangulize [i].Center + segmentsToTriangulize [i].Direction * 0.1f;
				BranchSegment endSegment = new BranchSegment (this, newCenter, segmentsToTriangulize [i].Direction, segmentsToTriangulize[i].Branch.DirectionFront, Vector2.one * 0.1f);
				List<Triangle> newTriangles = BranchSegment.TriangulateSegments (segmentsToTriangulize [i], endSegment);

				if (CheckForNewFilter (estimatedVerticesPerNewBranch)) {
					currentMeshDataIndex++;
				}
			}
			*/

			// Delete the filters that we don't need
			while(filterParent.transform.childCount > meshDatas.Count) {
				filterParent.transform.GetChild(0).SetParent (recycleParent.transform);
			}

			for (int i = 0; i < meshDatas.Count; i++) {
				meshFilters [i].sharedMesh = meshDatas [i].ToMesh ();
			}
		}
	}
} 