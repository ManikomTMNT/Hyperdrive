
using UnityEngine;

public class HomingMissile : MonoBehaviour {
	float speed = 60f;
	float turnSpeed = 30f;
	float lifetime = 14f;
	float acc = 0.2f;

	public Transform target;

	Rigidbody rb;
	float timer = 0f;

	void Start() {
		rb = GetComponent<Rigidbody>();
		target = GameObject.FindGameObjectWithTag ("Player").transform;

		rb.velocity = transform.forward * speed;
	}

	void FixedUpdate() {
		if (target != null) {
			Vector3 direction = target.position - transform.position;

			Quaternion targetRotation =
				Quaternion.LookRotation(direction);

			rb.MoveRotation(Quaternion.RotateTowards(
				rb.rotation,
				targetRotation,
				turnSpeed * Time.fixedDeltaTime
			));
		}
		speed += acc;

		// keep same speed
		rb.velocity = transform.forward * speed;
	}

	void Update() {
		timer += Time.deltaTime;

		if (timer >= lifetime) {
			Destroy(gameObject);
		}
	}

	/*void OnCollisionEnter(Collision collision) {
		Destroy(gameObject);
	}*/

	public void SetTarget(Transform newTarget) {
		target = newTarget;
	}

	void OnTriggerEnter(Collider other) {
		if (other.CompareTag("Player")) {
			other.GetComponent<PlayerMovement> ().GetHit (16, 1);
			Destroy(gameObject);
		}
	}
}
