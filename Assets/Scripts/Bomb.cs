using UnityEngine;

public class Bomb : MonoBehaviour
{
    public GameObject explosionPrefab;
    public float timeToExplode = 2f;

    void Start()
    {
        Invoke(nameof(Explode), timeToExplode);
    }

    void Explode()
    {
        Vector2 position = transform.position;

        Instantiate(explosionPrefab, position, Quaternion.identity);
        Instantiate(explosionPrefab, position + Vector2.up, Quaternion.identity);
        Instantiate(explosionPrefab, position + Vector2.down, Quaternion.identity);
        Instantiate(explosionPrefab, position + Vector2.left, Quaternion.identity);
        Instantiate(explosionPrefab, position + Vector2.right, Quaternion.identity);

        Destroy(gameObject);
    }
}