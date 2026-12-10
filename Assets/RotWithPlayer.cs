using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotWithPlayer : MonoBehaviour {
	Transform player;
	Camera cam;

	void Start() {
		player = GameObject.FindGameObjectWithTag("Player").transform;
		cam = Camera.main;
	}

	void LateUpdate() {
		transform.rotation =
			Quaternion.Inverse(cam.transform.rotation) * player.rotation;
	}
}