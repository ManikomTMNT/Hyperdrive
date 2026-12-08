using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	public Transform target;
	float followSpeed = 10f;
	public Vector3 offset = new Vector3(0, 2, -8);

	void Start() {
		target = GameObject.FindGameObjectWithTag ("Player").transform;
	}

	void LateUpdate() { // late update so it doesnt lag!
		Vector3 desiredPosition = target.position + target.rotation * offset;

		transform.position = Vector3.Lerp(
			transform.position,
			desiredPosition,
			followSpeed * Time.deltaTime
		);

		Quaternion desiredRotation = target.rotation;

		transform.rotation = Quaternion.Slerp(
			transform.rotation,
			desiredRotation,
			followSpeed * Time.deltaTime
		);
	}
}