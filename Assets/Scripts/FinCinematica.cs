using UnityEngine;
using UnityEngine.SceneManagement;

public class FinCinematica : MonoBehaviour
{
    // Duracion de la cinematica
    public float tiempo = 10f;

    void Start()
    {
        Invoke("CargarNivel", tiempo);
    }

    void CargarNivel()
    {
        SceneManager.LoadScene("1erPelea");
    }
}