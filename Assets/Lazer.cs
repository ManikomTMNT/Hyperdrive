
using UnityEngine;

public class Lazer : MonoBehaviour {
	public float speed = 740f;
	float lifetime = 5f;
	public bool enem;
	public GameObject explosionPrefab;

	void Start() {
		Rigidbody rb = GetComponent<Rigidbody>();

		rb.velocity = transform.forward * speed;

		Destroy(gameObject, lifetime);
	}

	void OnTriggerEnter(Collider other) {
		if (other.CompareTag("Asteroid") && !enem) {
			other.GetComponent<Asteroido> ().GetHit (1);

			Destroy(gameObject);
		}
		if (other.CompareTag ("EnemyShip") && !enem) {
			other.GetComponent<BaseEnemy> ().GetHit (1);
			Destroy(gameObject);
		}
		if (other.CompareTag ("Player") && enem) {
			other.GetComponent<PlayerMovement> ().GetHit (1, 0);
			Destroy(gameObject);
		}
	}
}
