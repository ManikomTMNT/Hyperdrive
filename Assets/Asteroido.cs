using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroido : MonoBehaviour {

	// Use this for initialization
	void Start () {
		if (transform.Find ("Sphere") != null) {
			ren = transform.Find ("Sphere").GetComponent<MeshRenderer> ();
		} else {
			ren = GetComponent<MeshRenderer> ();
		}
		oMat = ren.material;
	}

	public float hp = 25;
	public float sizeo = 3f;
	public GameObject explosionPrefab;
	MeshRenderer ren;
	public Material flashMat;
	Material oMat;

	public void GetHit(int dmg) {
		hp -= 1;
		StartCoroutine (Flash ());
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

	IEnumerator Flash() {
		ren.material = flashMat;
		yield return new WaitForSeconds (0.04f);
		ren.material = oMat;
	}
}
