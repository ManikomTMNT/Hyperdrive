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

	float acceleration = 30f;
	float maxSpeed = 200f;
	float turnSpeed = 100f;
	float firingRange = 300f;

	float fireRate = 2f;
	float fireTimer = 0f;
	float missileTimer = 0f;
	public Material[] flashMat;
	Material[] oMat;
	MeshRenderer ren;

	int enemyType = 2;

	float hp = 25;

	float preferredDistance = 60f;
	float distanceTolerance = 40f;

	public GameObject indicatorPrefab;
	Canvas canvas;

	GameObject indicator;
	RectTransform indicatorRect;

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
		if (enemyType == 1) {
			
			int laserCount = 9;
			float spreadAngle = 360f / laserCount;

			for (int i = 0; i < laserCount; i++) {
				float angle = Mathf.Lerp (-spreadAngle, spreadAngle, (float)i / (laserCount - 1));

				Quaternion rotation = leftBlaster.rotation * Quaternion.Euler (0, angle, 0);

				Vector3 position = Vector3.Lerp (
					                  leftBlaster.position,
					                  rightBlaster.position,
					                  (float)i / (laserCount - 1)
				                  );

				Instantiate (laserPrefab, position, rotation);
			}
		} else if (enemyType == 2) {
			// SPHERES
			int horizontalCount = 8;
			int verticalCount = 8;

			for (int y = 0; y < verticalCount; y++) {
				float verticalAngle = -90f + (180f / (verticalCount - 1)) * y;

				for (int x = 0; x < horizontalCount; x++) {
					float horizontalAngle = (360f / horizontalCount) * x;

					Vector3 direction = Quaternion.Euler(
						verticalAngle,
						horizontalAngle,
						0
					) * Vector3.forward;

					Quaternion rotation = Quaternion.LookRotation(direction);

					Instantiate(
						laserPrefab,
						transform.position,
						rotation
					);
				}
			}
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
