using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;

    private Rigidbody2D rb;
    private Vector2 direction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ChooseDirection();
        InvokeRepeating(nameof(ChooseDirection), 1.5f, 1.5f);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
    }

    void ChooseDirection()
    {
        int random = Random.Range(0, 4);

        if (random == 0) direction = Vector2.up;
        if (random == 1) direction = Vector2.down;
        if (random == 2) direction = Vector2.left;
        if (random == 3) direction = Vector2.right;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        ChooseDirection();

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("O jogador foi derrotado pelo inimigo!");
            Destroy(collision.gameObject);
        }
    }
}