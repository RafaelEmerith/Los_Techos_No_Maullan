using UnityEngine;
using UnityEngine.SceneManagement;

public class Fin3erPelea : MonoBehaviour
{
    public float tiempo = 10f;

    void Start()
    {
        Invoke("CambiarEscena", tiempo);
    }

    void CambiarEscena()
    {
        SceneManager.LoadScene("Animation_HuidaCloacas");
    }
}