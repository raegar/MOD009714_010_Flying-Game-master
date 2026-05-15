using UnityEngine;

public class CollectableSpawner : MonoBehaviour
{
    public GameObject collectablePrefab; // The collectable prefab to spawn
    public int numberOfCollectables = 10; // Number of collectables to spawn
    public float minRadius = 40f; // Minimum distance from the center
    public float maxRadius = 100f; // Maximum distance from the center
    
    void Start()
    {
        SpawnCollectables();
    }

    void SpawnCollectables()
    {
        for (int i = 0; i < numberOfCollectables; i++)
        {
            Vector3 randomPosition = GenerateRandomPosition(); // Generate a random position
            Instantiate(collectablePrefab, randomPosition, Quaternion.identity); // Spawn the collectable
        }
    }

    Vector3 GenerateRandomPosition()
    {
        float distance = Random.Range(minRadius, maxRadius); // Random distance from the center
        float angle = Random.Range(0f, Mathf.PI * 2); // Random angle in radians
        float height = Random.Range(0, distance); // Random height

        // Convert polar coordinates to Cartesian coordinates
        float x = distance * Mathf.Cos(angle);
        float z = distance * Mathf.Sin(angle);
        float y = height - distance / 2;
        // Assuming y = 0 for ground-level placement
        return new Vector3(x, y, z);
    }
}
