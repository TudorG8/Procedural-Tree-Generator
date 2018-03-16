using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class TestStuff : MonoBehaviour {
	public GameObject original            ;
	public GameObject rotation            ;
	public GameObject perpendicular       ;
	public GameObject rotatedPerpendicular;
	public GameObject actualRotation      ;

	public void Initiate(
		Vector3 original            , 
		Vector3 rotation            ,
		Vector3 perpendicular       , 
		Vector3 rotatedPerpendicular, 
		Vector3 actualRotation      ) 
	{
		this.original            .transform.position = original            ;
		this.rotation            .transform.position = rotation            ;
		this.perpendicular       .transform.position = perpendicular       ;
		this.rotatedPerpendicular.transform.position = rotatedPerpendicular;
		this.actualRotation      .transform.position = actualRotation      ;
	}

	void Update() {
		if (Selection.Contains (gameObject)) {
			Debug.DrawLine (original.transform.position, original.transform.position + Vector3.up, Color.red);
			Debug.DrawLine (original.transform.position, rotation.transform.position, Color.red);
			Debug.DrawLine (original.transform.position + Vector3.up, rotation.transform.position, Color.red);
			Debug.DrawLine (original.transform.position, perpendicular.transform.position, Color.green);
			Debug.DrawLine (original.transform.position, rotatedPerpendicular.transform.position, Color.blue);
		}
	}
}