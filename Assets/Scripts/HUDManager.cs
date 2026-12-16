
using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    public Image scoreDezena;
    public Image scoreNumber;
    public Sprite[] numeros;

    public Image[] coracoes;
    public Sprite coracaoCheio;

    void Start()
    {
        AtualizarHUD();
    }

    public void AtualizarHUD()
    {
        int moedas = Mathf.Clamp(GameManager.score, 0, 99);

        // Dezena
        if (scoreDezena != null)
        {
            scoreDezena.sprite = numeros[moedas / 10];
            scoreDezena.enabled = moedas >= 10;
        }

        // Unidade
        if (scoreNumber != null)
        {
            scoreNumber.sprite = numeros[moedas % 10];
        }

        // Corações
        for (int i = 0; i < coracoes.Length; i++)
        {
            if (coracoes[i] != null)
            {
                coracoes[i].enabled = i < GameManager.vidas;
            }
        }
    }
}
