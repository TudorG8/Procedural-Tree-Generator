using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour {
	public GameObject firstFocus;
	public GameObject secondFocus;
	public GameObject firstPos;
	public GameObject secondPos;
	public float percentage;

	void Update () {
		transform.position = Vector3.Lerp (firstPos.transform.position, secondPos.transform.position, percentage);

		transform.LookAt (Vector3.Lerp(firstFocus.transform.position, secondFocus.transform.position, percentage));
	}
}
