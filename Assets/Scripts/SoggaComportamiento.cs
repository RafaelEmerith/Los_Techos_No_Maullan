using UnityEngine;

public class SoggaComportamiento : EnemigoBase 
{
    [Header("Mecánica Especial: Furia")]
    [Tooltip("Porcentaje de vida (0.1 a 1.0) en el que Sogga se vuelve loco.")]
    public float umbralFuria = 0.5f; 
    
    private bool enFuria = false;
    private SistemaSalud miSalud;
    
    // Guardamos sus estadísticas normales
    private float velocidadOriginal;
    private float cooldownOriginal;
    
    // ¡EL RELOJ QUE FALTABA!
    private float temporizadorDecision = 0f; 

    protected override void Start()
    {
        base.Start(); 
        miSalud = GetComponent<SistemaSalud>();
        velocidadOriginal = velocidad;
        cooldownOriginal = cooldownAtaque;
    }

    protected override void ComportamientoIA()
    {
        // 1. CHECADOR DE FURIA
        if (miSalud != null && !enFuria)
        {
            if (miSalud.vidaActual <= miSalud.vidaMaxima * umbralFuria)
            {
                EntrarEnFuria();
            }
        }

        // 2. FASE DE DESCANSO
        if (temporizadorAtaque > 0)
        {
            Frenar(); 
            return; 
        }

        // Restamos tiempo al reloj de decisiones
        if (temporizadorDecision > 0) temporizadorDecision -= Time.deltaTime;

        // 3. TOMA DE DECISIONES
        if (distanciaActual <= distanciaAtaque)
        {
            Frenar(); 
            anim.SetTrigger("AtaqueRapido");
            temporizadorAtaque = cooldownAtaque;
            temporizadorDecision = 0f; 
        }
        else 
        {
            // Solo toma una decisión si su reloj llegó a cero
            if (temporizadorDecision <= 0)
            {
                int probabilidadDisparo = enFuria ? 40 : 20; 
                int dado = Random.Range(0, 100);

                if (dado < probabilidadDisparo)
                {
                    Frenar(); 
                    anim.SetTrigger("AtaqueDistancia");
                    temporizadorAtaque = cooldownAtaque;
                }
                else
                {
                    // Si decidió no disparar, se compromete a caminar hacia ti por 1 segundo
                    temporizadorDecision = 1.0f; 
                }
            }
            else
            {
                // Ejecuta la caminata mientras dura su decisión
                Mover(); 
            }
        }
    }

    private void EntrarEnFuria()
    {
        enFuria = true;
        velocidad = velocidadOriginal * 1.5f; 
        cooldownAtaque = cooldownOriginal * 0.5f; 
        Debug.Log("¡Sogga ha entrado en Fase de Furia!");
    }
}