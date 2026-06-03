using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSystem : MonoBehaviour
{
    // BOTON JUGAR
    public void Jugar()
    {
        // Carga la escena de la cinematica
        SceneManager.LoadScene("AnimacionEntrada");
    }

    // BOTON OPCIONES
    public void Opciones()
    {
        // Aqui puedes abrir un panel de opciones
        Debug.Log("Menu de opciones abierto");
    }

    // BOTON SALIR
    public void Salir()
    {
        Debug.Log("Saliendo del juego...");

        // Cierra el juego compilado
        Application.Quit();

        // Esto solo funciona dentro del editor de Unity
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}