using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(TreeScript))]
public class TreeScriptEditor : Editor {
	public override void OnInspectorGUI () {
		TreeScript script = (TreeScript)target;
		DrawDefaultInspector ();
		if (GUILayout.Button ("Generate Children")) {
			script.GenerateNewSetOfChildren ();
		}
	}
}
