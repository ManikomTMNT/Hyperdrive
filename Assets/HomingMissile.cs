
using UnityEngine;

public class HomingMissile : MonoBehaviour {
	public float speed = 45f;
	public float turnSpeed = 90f;
	public float lifetime = 24f;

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

		// keep same speed
		rb.velocity = transform.forward * speed;
	}

	void Update() {
		timer += Time.deltaTime;

		if (timer >= lifetime) {
			Destroy(gameObject);
		}
	}

	void OnCollisionEnter(Collision collision) {
		Destroy(gameObject);
	}

	public void SetTarget(Transform newTarget) {
		target = newTarget;
	}
}
