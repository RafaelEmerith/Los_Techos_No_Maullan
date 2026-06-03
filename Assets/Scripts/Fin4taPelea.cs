using UnityEngine;
using UnityEngine.SceneManagement;

public class Fin4taPelea : MonoBehaviour
{
    // Tiempo antes de cambiar de escena
    public float tiempo = 10f;

    void Start()
    {
        Invoke("CambiarEscena", tiempo);
    }

    void CambiarEscena()
    {
        SceneManager.LoadScene("Animation_Marquesa");
    }
}