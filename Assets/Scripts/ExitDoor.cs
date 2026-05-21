using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public GameObject victoryText;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            victoryText.SetActive(true);
            Debug.Log("Fase concluída! Você encontrou a saída.");
        }
    }
}