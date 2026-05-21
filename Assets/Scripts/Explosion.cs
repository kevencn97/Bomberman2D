using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float duration = 0.35f;

    void Start()
    {
        Destroy(gameObject, duration);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Destructible"))
        {
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Player"))
        {
            Debug.Log("O jogador foi derrotado pela explosão!");
            Destroy(collision.gameObject);
        }
    }
}