using UnityEngine;
using UnityEngine.SceneManagement;

public class Transicion_Pelea_Animation : MonoBehaviour
{
    // Tiempo antes de cambiar de escena
    public float tiempo = 5f;

    void Start()
    {
        Invoke("CargarNivel", tiempo);
    }

    void CargarNivel()
    {
        SceneManager.LoadScene("Animation_EntradaCasa");
    }
}