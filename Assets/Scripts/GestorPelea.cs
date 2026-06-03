using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // <-- Necesario para leer la tecla 'Esc'
using System.Collections; 

public class GestorPelea : MonoBehaviour
{
    [Header("Combatientes")]
    public SistemaSalud saludJugador;
    public SistemaSalud saludEnemigo;

    [Header("Transición de Victoria")]
    public float tiempoEsperaVictoria = 5f;
    public string siguienteEscena;

    [Header("Interfaz (UI)")]
    public GameObject pantallaGameOver;
    [Tooltip("Arrastra aquí el panel oscuro con tus botones de Continuar/Salir")]
    public GameObject pantallaPausa; 

    private bool batallaTerminada = false;
    private bool juegoPausado = false; // Variable para saber si el tiempo está congelado

    void Update()
    {
        // --- SISTEMA DE PAUSA CON 'ESC' ---
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            AlternarPausa();
        }

        // Si la pelea ya acabó, el árbitro deja de vigilar la salud
        if (batallaTerminada) return;

        // 1. SI EL JUGADOR PIERDE
        if (saludJugador != null && saludJugador.vidaActual <= 0)
        {
            batallaTerminada = true;
            if (pantallaGameOver != null) pantallaGameOver.SetActive(true);
        }
        // 2. SI EL ENEMIGO PIERDE
        else if (saludEnemigo != null && saludEnemigo.vidaActual <= 0)
        {
            batallaTerminada = true;
            StartCoroutine(EsperarYCargarNivel());
        }
    }

    // --- LÓGICA PARA CONGELAR EL TIEMPO ---
    public void AlternarPausa()
    {
        // No te deja pausar si ya estás en la pantalla de Game Over o viendo al enemigo morir
        if (batallaTerminada) return; 

        juegoPausado = !juegoPausado; // Invierte el estado (si estaba en false, pasa a true)

        if (juegoPausado)
        {
            Time.timeScale = 0f; // El motor de Unity detiene todas las físicas y animaciones
            if (pantallaPausa != null) pantallaPausa.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f; // El tiempo vuelve a correr normal
            if (pantallaPausa != null) pantallaPausa.SetActive(false);
        }
    }

    IEnumerator EsperarYCargarNivel()
    {
        yield return new WaitForSeconds(tiempoEsperaVictoria);
        SceneManager.LoadScene(siguienteEscena);
    }

    // --- FUNCIONES PARA TUS BOTONES ---
    public void ReiniciarPelea()
    {
        Time.timeScale = 1f; // ¡Obligatorio descongelar el tiempo antes de recargar!
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SalirAlMenu()
    {
        Time.timeScale = 1f; // ¡Obligatorio descongelar el tiempo antes de salir!
        SceneManager.LoadScene("Menu"); 
    }
}