using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunFollow : MonoBehaviour {
	public Transform target;
	public Vector3 offset = new Vector3(0, 1255, 0);

	void Start() {
		target = GameObject.FindGameObjectWithTag ("Player").transform;
	}

	void LateUpdate() { // late update so it doesnt lag!
		Vector3 desiredPosition = target.position + offset;

		transform.position = desiredPosition;
	}
}
