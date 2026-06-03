using UnityEngine;
using UnityEngine.SceneManagement;

public class FinHuidaCloacas : MonoBehaviour
{
    // Duración de la cinemática
    public float tiempo = 7.5f;

    void Start()
    {
        Invoke("CambiarEscena", tiempo);
    }

    void CambiarEscena()
    {
        SceneManager.LoadScene("4taPelea");
    }
}