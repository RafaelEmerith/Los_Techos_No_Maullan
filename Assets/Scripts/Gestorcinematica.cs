using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorCinematica : MonoBehaviour
{
    [Header("Configuración de la Cinemática")]
    [Tooltip("¿Cuántos segundos dura esta animación antes de pasar a lo siguiente?")]
    public float tiempoDuracion = 10f;
    
    [Tooltip("Escribe el nombre EXACTO de la escena que sigue")]
    public string siguienteEscena;

    void Start()
    {
        // Empieza a contar el tiempo en cuanto carga la escena
        Invoke("CambiarEscena", tiempoDuracion);
    }

    void CambiarEscena()
    {
        SceneManager.LoadScene(siguienteEscena);
    }
}