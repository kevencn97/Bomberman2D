using UnityEngine;

public class PlayerBomb : MonoBehaviour
{
    public GameObject bombPrefab;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PlaceBomb();
        }
    }

    void PlaceBomb()
    {
        Vector2 bombPosition = transform.position;

        Instantiate(bombPrefab, bombPosition, Quaternion.identity);
    }
}