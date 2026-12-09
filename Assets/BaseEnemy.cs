
using UnityEngine;

public class BaseEnemy : MonoBehaviour {
	public GameObject laserPrefab;
	public GameObject missilePrefab;
	public GameObject explosionPrefab;

	Rigidbody rb;
	Transform leftBlaster;
	Transform rightBlaster;
	Transform player;

	float acceleration = 30f;
	float maxSpeed = 200f;
	float turnSpeed = 100f;
	float firingRange = 300f;

	float fireRate = 4.5f;
	float fireTimer = 0f;
	float missileTimer = 0f;

	float hp = 25;

	float preferredDistance = 250f;
	float distanceTolerance = 40f;

	void Start() {
		player = GameObject.FindGameObjectWithTag("Player").transform;
		rb = GetComponent<Rigidbody>();

		leftBlaster = transform.Find("BlasterL");
		rightBlaster = transform.Find("BlasterR");
	}

	public void GetHit(int dmg) {
		hp -= dmg;

		if (hp <= 0) {
			GameObject i = Instantiate(
				explosionPrefab,
				transform.position,
				Quaternion.identity
			);

			i.transform.localScale = transform.localScale / 30f;
			Destroy(gameObject);
		}
	}

	void Update() {
		float distance = Vector3.Distance(transform.position, player.position);

		if (distance <= firingRange) {
			fireTimer += Time.deltaTime;
			missileTimer += Time.deltaTime;

			if (fireTimer >= fireRate) {
				Fire();
				fireTimer = 0f;
			}

			if (missileTimer >= 6f) {
				Instantiate(
					missilePrefab,
					leftBlaster.position,
					leftBlaster.rotation
				);

				missileTimer = 0f;
			}
		}
	}

	void FixedUpdate() {
		Vector3 toPlayer = player.position - transform.position;
		float distance = toPlayer.magnitude;
		Vector3 direction = toPlayer.normalized;

		Quaternion targetRotation = Quaternion.LookRotation(direction);

		rb.MoveRotation(Quaternion.RotateTowards(
			rb.rotation,
			targetRotation,
			turnSpeed * Time.fixedDeltaTime
		));

		float thrust = 0f;

		if (distance > preferredDistance + distanceTolerance) {
			thrust = 1f;
		}
		else if (distance < preferredDistance - distanceTolerance) {
			thrust = -1f;
		}

		rb.AddForce(transform.forward * acceleration * thrust);

		if (rb.velocity.magnitude > maxSpeed) {
			rb.velocity = rb.velocity.normalized * maxSpeed;
		}
	}

	void Fire() {
		Instantiate(
			laserPrefab,
			leftBlaster.position,
			leftBlaster.rotation
		);
	}
}
