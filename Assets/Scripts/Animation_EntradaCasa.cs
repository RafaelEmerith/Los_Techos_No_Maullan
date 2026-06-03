using UnityEngine;
using UnityEngine.SceneManagement;

public class FinEntradaCasa : MonoBehaviour
{
    // Duración de la cinemática
    public float tiempo = 8.8f;

    void Start()
    {
        Invoke("CambiarEscena", tiempo);
    }

    void CambiarEscena()
    {
        SceneManager.LoadScene("3erPelea");
    }
}