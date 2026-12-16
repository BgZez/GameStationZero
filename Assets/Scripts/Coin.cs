
using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool coletada = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (coletada) return;

        if (collision.CompareTag("Player") ||
            collision.transform.root.CompareTag("Player"))
        {
            coletada = true;

            GameManager.score++;

            Debug.Log("MOEDAS: " + GameManager.score);

            HUDManager hud = FindObjectOfType<HUDManager>();

            if (hud != null)
            {
                hud.AtualizarHUD();
            }

            Destroy(gameObject);
        }
    }
}
