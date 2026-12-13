
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour {
	float acceleration = 26f;
	float mouseTurnSpeed = 300f;
	float maxSpeed = 200f;
	float brakeStrength = 14f;

	float fireRate = 0.25f;
	float fireDelay = 0.15f;
	float timero = 0f;
	int hp = 250;

	private Rigidbody rb;

	public GameObject laserPrefab;
	public GameObject explosionPrefab;
	public GameObject explosionPrefab2;
	Transform leftBlaster;
	Transform rightBlaster;

	UnityEngine.UI.Image crosshair;
	public float aimDistance = 10000f;

	Canvas canv;

	void Start() {
		rb = GetComponent<Rigidbody>();
		leftBlaster = transform.Find ("BlasterL");
		rightBlaster = transform.Find ("BlasterR");
		canv = GameObject.FindGameObjectWithTag ("Canv").GetComponent<Canvas>();
		crosshair = canv.transform.Find ("Crosshair").GetComponent<UnityEngine.UI.Image> ();
	}

	public void GetHit(int dmg, int sort) {
		if (sort == 0) {
			GameObject i = Instantiate (
				              explosionPrefab,
				              transform.position,
				              Quaternion.identity
			              );

			i.transform.localScale = Vector3.one * 0.3f;
			hp -= dmg;
		} else if (sort == 1) {
			GameObject i = Instantiate (
				explosionPrefab2,
				transform.position,
				Quaternion.identity
			);

			i.transform.localScale = Vector3.one * 0.3f;
			hp -= dmg;
		}

		if (hp <= 0) {
			UnityEngine.SceneManagement.SceneManager.LoadScene ("Title");
		}
	}

	void Update() {
		timero += Time.deltaTime;
		// Debug.Log (Input.GetButton("Fire"));
		if (timero >= fireRate && Input.GetButton("Fire")) {
			//Debug.Log ("feuhiehf");
			Fire();
			timero = fireDelay;
		}

		// crosshair crap
		Vector3 leftHit = leftBlaster.position + leftBlaster.forward * aimDistance;
		Vector3 rightHit = rightBlaster.position + rightBlaster.forward * aimDistance;

		Vector3 midpoint = (leftHit + rightHit) * 0.5f;

		Vector3 screenPos = Camera.main.WorldToScreenPoint(midpoint);

		if (screenPos.z > 0) {
			crosshair.enabled = true;

			Vector2 localPoint;

			RectTransformUtility.ScreenPointToLocalPointInRectangle(
				canv.transform as RectTransform,
				screenPos,
				canv.renderMode == RenderMode.ScreenSpaceOverlay ? null : canv.worldCamera,
				out localPoint
			);

			crosshair.rectTransform.localPosition = localPoint;
		} else {
			crosshair.enabled = false;
		}
	}

	void FixedUpdate() {
		float thrust = Input.GetAxis("Vertical");
		float strafe = Input.GetAxis("Horizontal");

		Vector3 forward = transform.forward;
		rb.AddForce(
			forward * thrust * acceleration
		);

		rb.AddForce(
			transform.right * strafe * acceleration
		);

		if (Input.GetButtonDown ("Ultra")) {
			rb.AddForce (
				forward * 35000f,
				ForceMode.Impulse
			);
		}

		if (Input.GetAxisRaw ("Horizontal") != 0 || Input.GetAxisRaw ("Vertical") != 0) {
			transform.Find ("Blasters").gameObject.SetActive (true);
		} else {
			transform.Find ("Blasters").gameObject.SetActive (false);
		}

		// brakes
		if (Input.GetButton("Brakes")) {
			rb.velocity = Vector3.MoveTowards(
				rb.velocity, Vector3.zero,
				brakeStrength * Time.fixedDeltaTime
			);
		}

		if (Input.GetButton("UltraBrake")) {// stabilize ship
			rb.angularVelocity = Vector3.MoveTowards(
				rb.angularVelocity, Vector3.zero,
				brakeStrength * 0.075f * Time.fixedDeltaTime
			);
		}

		if (rb.velocity.magnitude > maxSpeed) {
			rb.velocity = rb.velocity.normalized * maxSpeed;
		}

		// rotato
		float mouseX = Input.GetAxis("Mouse X");
		float mouseY = Input.GetAxis("Mouse Y");

		transform.Rotate(
			-mouseY * mouseTurnSpeed * Time.deltaTime,
			mouseX * mouseTurnSpeed * Time.deltaTime,
			0f,
			Space.Self
		);

		canv.transform.Find("VelText").GetComponent<UnityEngine.UI.Text>().text = rb.velocity.magnitude.ToString("F1") + " m/s";
		canv.transform.Find("HPText").GetComponent<UnityEngine.UI.Text>().text = hp.ToString() + " HP";
		canv.transform.Find("CoordsText").GetComponent<UnityEngine.UI.Text>().text =
			transform.position.x.ToString("F1") + ", " +
			transform.position.y.ToString("F1") + ", " +
			transform.position.z.ToString("F1");
		Vector3 rotation = transform.eulerAngles;

		float pitch = Mathf.DeltaAngle(0, rotation.x);
		float yaw = Mathf.DeltaAngle(0, rotation.y);
		float roll = Mathf.DeltaAngle(0, rotation.z);

		canv.transform.Find("DirText").GetComponent<UnityEngine.UI.Text>().text =
			"PITCH: " + pitch.ToString("F1") + "°\n" +
			"YAW: " + yaw.ToString("F1") + "°\n" +
			"ROLL: " + roll.ToString("F1") + "°";
	}

	void Fire() {
		Instantiate(
			laserPrefab,
			leftBlaster.position,
			leftBlaster.rotation
		);
		Instantiate(
			laserPrefab,
			rightBlaster.position,
			rightBlaster.rotation
		);
	}
}
