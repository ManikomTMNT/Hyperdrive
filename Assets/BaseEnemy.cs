using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEnemy : MonoBehaviour {
	public GameObject laserPrefab;
	public GameObject missilePrefab;
	public GameObject explosionPrefab;

	Rigidbody rb;
	Transform leftBlaster;
	Transform rightBlaster;
	Transform player;

	public Material[] flashMat;
	Material[] oMat;
	MeshRenderer ren;

	public int enemyType = 1;

	float acceleration;
	float maxSpeed;
	float turnSpeed;
	float firingRange = 300f;

	float fireRate;
	float fireTimer;
	float missileRate;
	float missileTimer;

	float hp = 25;

	float preferredDistance = 60f;
	float distanceTolerance = 40f;

	public GameObject indicatorPrefab;
	Canvas canvas;

	GameObject indicator;
	RectTransform indicatorRect;

	void Configuro() {
		switch (enemyType) {
		case 1: // the fast one
			hp = 8;
			acceleration = 70f;
			maxSpeed = 300f;
			turnSpeed = 220f;
			preferredDistance = 60f;
			distanceTolerance = 30f;
			fireRate = 2f;
			break;

		case 2: // missile-r
			hp = 30;
			acceleration = 25f;
			maxSpeed = 140f;
			turnSpeed = 75f;
			preferredDistance = 180f;
			distanceTolerance = 40f;
			missileRate = 6f;
			break;

		case 3: // normal????
			hp = 18;
			acceleration = 35f;
			maxSpeed = 190f;
			turnSpeed = 130f;
			preferredDistance = 100f;
			distanceTolerance = 30f;
			fireRate = 0.65f;
			break;

		case 4: // heavy
			hp = 100;
			acceleration = 12f;
			maxSpeed = 90f;
			turnSpeed = 50f;
			preferredDistance = 200f;
			distanceTolerance = 50f;
			fireRate = 2.5f;
			missileRate = 7f;
			break;

		case 5: // Normal
			hp = 25;
			acceleration = 30f;
			maxSpeed = 200f;
			turnSpeed = 100f;
			preferredDistance = 100f;
			distanceTolerance = 40f;
			fireRate = 2f;
			missileRate = 6f;
			break;
		}
	}

	void Start() {
		player = GameObject.FindGameObjectWithTag("Player").transform;
		rb = GetComponent<Rigidbody>();
		ren = GetComponent<MeshRenderer> ();
		fireTimer = -Random.value * 3;
		missileTimer = -Random.value * 3;

		leftBlaster = transform.Find("BlasterL");
		rightBlaster = transform.Find("BlasterR");
		oMat = ren.materials;
		canvas = GameObject.FindGameObjectWithTag ("Canv").GetComponent<Canvas> ();

		enemyType = Random.Range(1, 6);
		Configuro ();
	}

	public void GetHit(int dmg) {
		hp -= dmg;
		StartCoroutine (Flash ());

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
		float distance = Vector3.Distance(
			transform.position,
			player.position
		);

		if (distance <= firingRange) {

			if (enemyType == 1 || enemyType == 3 || enemyType == 4 || enemyType == 5) {
				fireTimer += Time.deltaTime;

				if (fireTimer >= fireRate) {
					Fire();
					fireTimer = 0f;
				}
			}

			if (enemyType == 2 || enemyType == 4 || enemyType == 5) {
				missileTimer += Time.deltaTime;

				if (missileTimer >= missileRate) {
					FireMissiles();
					missileTimer = 0f;
				}
			}
		}

		UpdateIndicator();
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
		if (enemyType == 1) { // fast enemy
			FireLaserArray(3, 15f);
		}

		else if (enemyType == 3) {
			// pefectly aimed!
			Vector3 direction = player.position - leftBlaster.position;

			Quaternion rotation = Quaternion.LookRotation(direction);

			Instantiate(
				laserPrefab,
				leftBlaster.position,
				rotation
			);
		}

		else if (enemyType == 4) {
			FireLaserArray(9, 40f);
		}
		else if (enemyType == 5) {
			FireLaserArray(3, 15f);
		}
	}

	void FireLaserArray(int count, float spread) {
		for (int i = 0; i < count; i++) {
			float angle = Mathf.Lerp(-spread,spread, (float)i / (count - 1));

			Quaternion rotation =
				leftBlaster.rotation * Quaternion.Euler(0, angle, 0);

			Vector3 position = Vector3.Lerp(
				leftBlaster.position,
				rightBlaster.position,
				(float)i / (count - 1)
			);

			Instantiate(laserPrefab, position, rotation);
		}
	}

	void FireMissiles() {
		Vector3 toPlayer = player.position - transform.position;

		if (enemyType == 2) {
			// missiler
			int count = 8;

			for (int i = 0; i < count; i++) {
				float angle = 360f / count * i;

				Quaternion rotation =
					Quaternion.Euler(0, angle, 0) *
					Quaternion.LookRotation(toPlayer);

				Vector3 direction = rotation * Vector3.forward;

				Instantiate(
					missilePrefab,
					transform.position + direction * 3f,
					rotation
				);
			}
		}

		else if (enemyType == 4) {
			// EHEAVY
			int count = 5;

			for (int i = 0; i < count; i++) {
				float angle = Mathf.Lerp(-30f, 30f, (float)i / (count - 1));

				Quaternion rotation =
					Quaternion.LookRotation(toPlayer) *
					Quaternion.Euler(0, angle, 0);

				Instantiate(
					missilePrefab,
					leftBlaster.position,
					rotation
				);
			}
		}
		else if (enemyType == 5) {
			Instantiate(
				missilePrefab,
				leftBlaster.position,
				leftBlaster.rotation
			);
		}
	}

	IEnumerator Flash() {
		ren.materials = flashMat;
		yield return new WaitForSeconds (0.04f);
		ren.materials = oMat;
	}

	void UpdateIndicator() {
		Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);

		bool behind = screenPos.z < 0;

		bool onScreen = !behind &&
			screenPos.x >= 0 && screenPos.x <= Screen.width &&
			screenPos.y >= 0 && screenPos.y <= Screen.height;

		if (onScreen) {
			if (indicator != null) {
				Destroy(indicator);
				indicator = null;
			}

			return;
		}

		if (indicator == null) {
			indicator = Instantiate(indicatorPrefab, canvas.transform);
			indicatorRect = indicator.GetComponent<RectTransform>();
		}

		if (behind) {
			screenPos.x = Screen.width - screenPos.x;
			screenPos.y = Screen.height - screenPos.y;
		}

		Vector2 direction = new Vector2(
			screenPos.x - Screen.width / 2f,
			screenPos.y - Screen.height / 2f
		).normalized;

		float padding = 50f;

		float halfWidth = Screen.width / 2f - padding;
		float halfHeight = Screen.height / 2f - padding;

		float scale = Mathf.Min(
			halfWidth / Mathf.Max(Mathf.Abs(direction.x), 0.001f),
			halfHeight / Mathf.Max(Mathf.Abs(direction.y), 0.001f)
		);

		Vector2 pos = direction * scale;

		indicatorRect.position = new Vector3(
			Screen.width / 2f + pos.x,
			Screen.height / 2f + pos.y,
			0
		);

		indicatorRect.rotation = Quaternion.Euler(
			0, 0,
			Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f
		);
	}
}
