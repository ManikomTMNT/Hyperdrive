using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroido : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}

	public float hp = 25;
	public float sizeo = 3f;
	public GameObject explosionPrefab;


	public void GetHit(int dmg) {
		hp -= 1;
		if (hp <= 0) {
			Destroy (gameObject);
			GameObject i = Instantiate(
				explosionPrefab,
				transform.position,
				Quaternion.identity
			);
			i.transform.localScale = transform.localScale / sizeo;
		}
	}
}
