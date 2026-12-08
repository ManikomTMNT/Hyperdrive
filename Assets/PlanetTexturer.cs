using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetTexturer : MonoBehaviour {
	public Material[] materials;

	void Start() {
		Renderer rend = GetComponent<Renderer>();

		rend.material = materials[
			Random.Range(0, materials.Length)
		];
	}
}
