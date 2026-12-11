
using UnityEngine;

public class EnemSpawner : MonoBehaviour {
	public GameObject enemyPrefab;

	public float spawnInterval = 8f;
	public int maxEnemies = 6;

	public float spawnRadius = 300f;
	public float minimumDistance = 100f;

	float timer = 99f;
	Transform player;

	void Start() {
		player = GameObject.FindGameObjectWithTag("Player").transform;
	}

	void Update() {
		timer += Time.deltaTime;

		if (timer >= spawnInterval) {
			timer = 0f;

			GameObject[] enemies = GameObject.FindGameObjectsWithTag("EnemyShip");

			if (enemies.Length < maxEnemies) {
				SpawnEnemy();
			}
		}
	}

	void SpawnEnemy() {
		GameObject enemy = Instantiate(
			enemyPrefab,
			Vector3.zero,
			Random.rotation
		);

		Collider col = enemy.GetComponent<Collider>();
		float realRadius = col.bounds.extents.magnitude;

		float dist = Random.Range(
			minimumDistance + realRadius,
			spawnRadius + realRadius
		);

		enemy.transform.position = player.position + Random.onUnitSphere * dist;
		enemy.transform.localScale = new Vector3 (130, 130, 130);
	}
}
