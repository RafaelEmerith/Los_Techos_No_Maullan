using UnityEngine;

public class heckerComportamiento : EnemigoBase 
{
    [Header("Hecker (Jefe Tutorial)")]
    public float distanciaParaDisparar = 5.0f;
    public float tiempoVulnerabilidadExtra = 1.5f; 

    protected override void ComportamientoIA()
    {
        // 1. FASE DE DESCANSO (La ventana para el jugador)
        if (temporizadorAtaque > 0)
        {
            // LA SOLUCIÓN AL ACORRALAMIENTO:
            // Si está descansando pero está muy pegado a ti, da unos pasos para atrás
            if (distanciaActual <= distanciaAtaque)
            {
                Retroceder();
            }
            else
            {
                Frenar(); 
            }
            return; 
        }

        // 2. FASE DE DECISIÓN
        if (distanciaActual >= distanciaParaDisparar)
        {
            Frenar(); 
            anim.SetTrigger("AtaqueDistancia");
            InstanciarProyectil();
            temporizadorAtaque = cooldownAtaque + tiempoVulnerabilidadExtra;
        }
        else if (distanciaActual <= distanciaAtaque)
        {
            Frenar(); 
            anim.SetTrigger("AtaqueRapido");
            EjecutarGolpeFisico(danoMelee); 
            temporizadorAtaque = cooldownAtaque + tiempoVulnerabilidadExtra;
        }
        else
        {
            Mover();
        }
    }

    // --- NUEVA FUNCIÓN PARA DARTE ESPACIO ---
    private void Retroceder()
    {
        // Calcula dónde estás tú para caminar hacia el lado contrario
        float direccionX = transform.position.x - player.position.x;
        
        // Si el jugador está a la izquierda (negativo), camina a la derecha (positivo) y viceversa
        float direccionHuir = direccionX > 0 ? 1 : -1;
        
        // Aplica el movimiento de reversa usando la física heredada
        rb.linearVelocity = new Vector2(direccionHuir * velocidad, rb.linearVelocity.y);
        anim.SetBool("isWalking", true);
        
        MirarAlJugador(); // Heredado de EnemigoBase para que retroceda sin darte la espalda
    }
}