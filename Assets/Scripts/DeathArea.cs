
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DeathArea : MonoBehaviour
{
    private bool morreu = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        bool jogador =
            collision.CompareTag("Player") ||
            collision.transform.root.CompareTag("Player") ||
            (collision.attachedRigidbody != null &&
             collision.attachedRigidbody.CompareTag("Player"));

        if (!jogador || morreu) return;

        morreu = true;

        GameManager.vidas = Mathf.Max(0, GameManager.vidas - 1);
        GameManager.score = 0;

        Debug.Log("VIDAS RESTANTES: " + GameManager.vidas);

        HUDManager hud = FindObjectOfType<HUDManager>();

        if (hud != null)
            hud.AtualizarHUD();

        StartCoroutine(ReiniciarFase());
    }

    IEnumerator ReiniciarFase()
    {
        yield return new WaitForSeconds(0.5f);

        if (GameManager.vidas <= 0)
        {
            GameManager.vidas = 3;
            GameManager.score = 0;

            SceneManager.LoadScene("Level 1");
        }
        else
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name
            );
        }
    }
}
