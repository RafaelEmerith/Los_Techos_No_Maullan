using UnityEngine;
using UnityEngine.SceneManagement;

public class IrAAnimationLinea12 : MonoBehaviour
{
    // Tiempo antes de cambiar de escena
    public float tiempo = 490f;

    void Start()
    {
        Invoke("CambiarEscena", tiempo);
    }

    void CambiarEscena()
    {
        SceneManager.LoadScene("Animation_Linea12");
    }
}