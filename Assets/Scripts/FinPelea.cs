using UnityEngine;
using UnityEngine.SceneManagement;

public class FinPelea : MonoBehaviour
{
    // Tiempo antes de cambiar de escena
    public float tiempo = 5f;

    void Start()
    {
        Invoke("CargarNivel", tiempo);
    }

    void CargarNivel()
    {
        SceneManager.LoadScene("2daPelea");
    }
}