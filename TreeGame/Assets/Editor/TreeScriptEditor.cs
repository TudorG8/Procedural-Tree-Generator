using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(TreeScript))]
public class TreeScriptEditor : Editor {
	public override void OnInspectorGUI () {
		TreeScript script = (TreeScript)target;
		DrawDefaultInspector ();
		if (GUILayout.Button ("Grow Height")) {
			script.GrowHeight ();
		}
		if (GUILayout.Button ("Create Children")) {
			script.CreateChildren ();
		}
		if (GUILayout.Button ("Grow Width")) {
			script.GrowWidth ();
		}
		if (GUILayout.Button ("Grow Width")) {
			script.TestGrowth ();
		}
	}
}
