using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UsefullMethods : MonoBehaviour {
	public static Vector3 RotateAroundPoint(Vector3 point, Vector3 origin, Vector3 angles) { 
		return Quaternion.Euler (angles) * (point - origin) + origin;
	}
}
