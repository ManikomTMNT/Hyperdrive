
using UnityEngine;

public class AsteroidSpawner : MonoBehaviour {
	public GameObject asteroidPrefab;
	Transform player;

	public int asteroidCount = 150;

	public float minVelocity = 0f;
	public float maxVelocity = 15f;

	public float spawnRadius = 300f;
	public float minimumDistance = 50f;

	public float minScale = 2f;
	public float maxScale = 12f;
	public float mass = 4f;

	void Start() {
		player = GameObject.FindGameObjectWithTag("Player").transform;
		for (int i = 0; i < asteroidCount; i++) {
			SpawnAsteroid();
		}
	}

	void SpawnAsteroid() {
		float scale = Random.Range(minScale, maxScale);

		GameObject asteroid = Instantiate(asteroidPrefab, Vector3.zero, Random.rotation);
		asteroid.transform.localScale *= scale;

		Collider col = asteroid.GetComponent<Collider>();
		float realRadius = col.bounds.extents.magnitude; // conservative, covers any shape

		float dist = Random.Range(minimumDistance + realRadius, spawnRadius + realRadius);
		asteroid.transform.position = player.position + Random.onUnitSphere * dist;

		Rigidbody rb = asteroid.GetComponent<Rigidbody>();

		rb.mass = mass;
		rb.velocity = Random.onUnitSphere * Random.Range(minVelocity, maxVelocity);
	}
}