using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour {
	public GameObject obj;
	public float speed;

	void Update() {
		obj.transform.Rotate (new Vector3 (0, speed * Time.deltaTime, 0));
	}
}
