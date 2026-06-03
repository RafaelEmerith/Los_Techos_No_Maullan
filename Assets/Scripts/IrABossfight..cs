using UnityEngine;
using UnityEngine.SceneManagement;

public class IrABossfight : MonoBehaviour
{
    // Duración de la cinemática
    public float tiempo = 325f;

    void Start()
    {
        Invoke("CambiarEscena", tiempo);
    }

    void CambiarEscena()
    {
        SceneManager.LoadScene("Bossfight");
    }
}