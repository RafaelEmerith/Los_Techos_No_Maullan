using UnityEngine;

public class BingusComportamiento : EnemigoBase 
{
    [Header("Dificultad Dinámica Automática")]
    public int nivelJugador = 1; // Se actualizará solo en el Inspector

    private float temporizadorDecision = 0f;
    private SistemaSalud saludJugador; // Referencia para espiar tu vida

    protected override void ComportamientoIA()
    {
        // 0. VINCULAR LA VIDA DEL JUGADOR (Se conecta automáticamente)
        if (saludJugador == null && player != null)
        {
            saludJugador = player.GetComponent<SistemaSalud>();
        }

        // 1. DIFICULTAD DINÁMICA (Matemáticas en tiempo real)
        if (saludJugador != null)
        {
            // Calculamos qué porcentaje de vida te queda (Ej. 80 de 100 = 0.8)
            float porcentajeVida = saludJugador.vidaActual / saludJugador.vidaMaxima;
            
            // Lo multiplicamos por 10 para sacar un nivel del 1 al 10
            nivelJugador = Mathf.Clamp(Mathf.RoundToInt(porcentajeVida * 10f), 1, 10);
        }

        // 2. FASE DE DESCANSO
        if (temporizadorAtaque > 0)
        {
            Frenar(); 
            return; 
        }

        if (temporizadorDecision > 0) temporizadorDecision -= Time.deltaTime;

        // 3. FASE DE DECISIÓN
        if (distanciaActual <= distanciaAtaque)
        {
            // Golpe a quemarropa garantizado
            Frenar(); 
            anim.SetTrigger("AtaqueRapido");
            temporizadorAtaque = cooldownAtaque;
            temporizadorDecision = 0f; 
        }
        else 
        {
            if (temporizadorDecision <= 0)
            {
                // El nivel del jugador ahora dicta qué tan probable es que te dispare
                int probabilidadDisparar = 40 + (nivelJugador * 5);
                int dado = Random.Range(0, 100);

                if (dado < probabilidadDisparar)
                {
                    Frenar(); 
                    anim.SetTrigger("AtaqueDistancia");
                    temporizadorAtaque = cooldownAtaque;
                }
                else
                {
                    temporizadorDecision = 1.0f; // Caminará hacia ti 1 segundo
                }
            }
            else
            {
                Mover(); // Ejecuta la caminata
            }
        }
    }
}