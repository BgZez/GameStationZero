
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static int score = 0;
    public static int vidas = 3;

    private static GameManager instancia;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}





