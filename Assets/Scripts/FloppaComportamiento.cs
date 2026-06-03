using UnityEngine;

public class FloppaComportamiento : EnemigoBase 
{
    [Header("Mecánica de Jefe Final: Floppa (Adaptativo)")]
    [Tooltip("Nivel de aprendizaje actual de Floppa (1 a 10). Sube automáticamente.")]
    public int nivelInteligencia = 1;
    
    private SistemaSalud saludJugador;
    private SistemaSalud miSalud;
    private float temporizadorDecision = 0f;
    
    // Variables de memoria para el aprendizaje
    private float cooldownOriginal;
    private float vidaAnterior;

    protected override void Start()
    {
        base.Start(); 
        
        miSalud = GetComponent<SistemaSalud>();
        
        // Floppa espía desde el principio la salud del jugador
        if (player != null) saludJugador = player.GetComponent<SistemaSalud>();
        
        cooldownOriginal = cooldownAtaque;
        if (miSalud != null) vidaAnterior = miSalud.vidaActual;
    }

    protected override void ComportamientoIA()
    {
        // --- 1. SISTEMA DE APRENDIZAJE CONSTANTE ---
        if (miSalud != null && miSalud.vidaActual < vidaAnterior)
        {
            // Cada vez que logras hacerle daño, Floppa analiza tus patrones
            AprenderDelJugador();
            vidaAnterior = miSalud.vidaActual;
        }

        // --- 2. FASE DE DESCANSO (La paciencia que lo caracteriza) ---
        if (temporizadorAtaque > 0)
        {
            Frenar(); 
            return; 
        }

        if (temporizadorDecision > 0) temporizadorDecision -= Time.deltaTime;

        // --- 3. TOMA DE DECISIONES INTELIGENTE ---
        if (distanciaActual <= distanciaAtaque)
        {
            // Castigo cuerpo a cuerpo. Su velocidad de ataque mejora con su inteligencia.
            Frenar(); 
            anim.SetTrigger("AtaqueRapido");
            
            // Entre más aprende, menos tiempo de descanso te deja
            temporizadorAtaque = cooldownOriginal - (nivelInteligencia * 0.1f);
            temporizadorDecision = 0f; 
        }
        else 
        {
            if (temporizadorDecision <= 0)
            {
                // Floppa analiza tu estado de salud para elegir su ataque
                float porcentajeVidaJugador = 1f;
                if (saludJugador != null)
                {
                    porcentajeVidaJugador = saludJugador.vidaActual / saludJugador.vidaMaxima;
                }

                // Matemáticas de estrategia: 
                // Si tienes mucha vida, te lanza magia a distancia para desgastarte.
                // Si tienes poca vida o él ya es muy inteligente, prefiere acercarse para rematarte.
                int probabilidadDisparo = 20 + Mathf.RoundToInt(porcentajeVidaJugador * 50) - (nivelInteligencia * 3);
                int dado = Random.Range(0, 100);

                if (dado < probabilidadDisparo)
                {
                    Frenar(); 
                    anim.SetTrigger("AtaqueDistancia");
                    temporizadorAtaque = cooldownOriginal - (nivelInteligencia * 0.05f);
                }
                else
                {
                    // Conforme sube su inteligencia, piensa y cambia de plan en fracciones de segundo
                    temporizadorDecision = 1.5f - (nivelInteligencia * 0.12f); 
                }
            }
            else
            {
                // Es un jefe imponente que avanza lentamente hacia ti
                Mover(); 
            }
        }
    }

    private void AprenderDelJugador()
    {
        if (nivelInteligencia < 10 && miSalud != null)
        {
            // Calcula qué porcentaje de su propia vida ha perdido
            float porcentajeVidaPerdida = 1f - (miSalud.vidaActual / miSalud.vidaMaxima);
            
            // Escala su inteligencia del 1 al 10 progresivamente a lo largo de la pelea
            nivelInteligencia = 1 + Mathf.FloorToInt(porcentajeVidaPerdida * 10f);
            
            Debug.Log("Floppa se adapta a tu estilo de combate... Inteligencia actual: Nivel " + nivelInteligencia);
        }
    }
}