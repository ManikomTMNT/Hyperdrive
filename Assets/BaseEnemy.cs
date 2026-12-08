using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEnemy : MonoBehaviour {
	public GameObject laserPrefab;

	Rigidbody rb;
	Transform leftBlaster;
	Transform rightBlaster;
	Transform player;

	float acceleration = 30f;
	float maxSpeed = 200f;
	float turnSpeed = 100f;
	float firingRange = 300f;

	float fireRate = 1f;
	float fireTimer = 0f;
	float hp = 25;

	float preferredDistance = 250f;
	float distanceTolerance = 40f;

	int behaviour;

	float strafeDirection;
	float strafeTimer;
	public GameObject explosionPrefab;

	void Start() {
		player = GameObject.FindGameObjectWithTag("Player").transform;
		rb = GetComponent<Rigidbody>();

		leftBlaster = transform.Find("BlasterL");
		rightBlaster = transform.Find("BlasterR");

		behaviour = Random.Range(0, 3);
		strafeDirection = Random.Range(0, 2) == 0 ? -1f : 1f;
	}

	public void GetHit(int dmg) {
		hp -= 1;
		if (hp <= 0) {
			Destroy (gameObject);
			GameObject i = Instantiate(
				explosionPrefab,
				transform.position,
				Quaternion.identity
			);
			i.transform.localScale = transform.localScale / 30f;
		}
	}

	void Update() {
		fireTimer += Time.deltaTime;

		if (fireTimer >= fireRate) {
			if (Vector3.Distance(transform.position, player.position) <= firingRange) {
				Fire();
			}

			fireTimer = 0f;
		}

		strafeTimer -= Time.deltaTime;

		if (strafeTimer <= 0f) {
			strafeDirection *= -1f;
			strafeTimer = Random.Range(2f, 5f);
		}
	}
	void FixedUpdate() {
		Vector3 toPlayer = player.position - transform.position;
		float distance = toPlayer.magnitude;

		Vector3 direction = toPlayer.normalized;
		Vector3 movement = direction;

		if (distance <= firingRange) {
			// atk mode
			if (distance < preferredDistance - distanceTolerance) {
				movement = -direction;
			}
			else if (distance > preferredDistance + distanceTolerance) {
				movement = direction;
			}
			else {
				movement = Vector3.zero;
			}

			// stratfers
			if (behaviour == 1) {
				Vector3 side = Vector3.Cross(direction, Vector3.up);
				movement = (movement + side * strafeDirection).normalized;
			}
		}
		else {
			// approch
			if (behaviour == 1) {
				Vector3 side = Vector3.Cross(direction, Vector3.up);
				movement = (direction * 0.3f + side * strafeDirection).normalized;
			}
			else {
				movement = direction;
			}
		}

		if (movement.sqrMagnitude > 0.01f) {
			Quaternion targetRotation = Quaternion.LookRotation(movement);

			rb.MoveRotation(Quaternion.RotateTowards(
				rb.rotation,
				targetRotation,
				turnSpeed * Time.fixedDeltaTime
			));
		}

		rb.AddForce(transform.forward * acceleration);

		if (rb.velocity.magnitude > maxSpeed) {
			rb.velocity = rb.velocity.normalized * maxSpeed;
		}
	}

	void Fire() {
		int laserCount = 5;
		float spreadAngle = 15f;

		for (int i = 0; i < laserCount; i++) {
			float angle = Mathf.Lerp(-spreadAngle, spreadAngle, (float)i / (laserCount - 1));

			Quaternion rotation = leftBlaster.rotation * Quaternion.Euler(0, angle, 0);

			Vector3 position = Vector3.Lerp(
				leftBlaster.position,
				rightBlaster.position,
				(float)i / (laserCount - 1)
			);

			Instantiate(laserPrefab, position, rotation);
		}
	}
}