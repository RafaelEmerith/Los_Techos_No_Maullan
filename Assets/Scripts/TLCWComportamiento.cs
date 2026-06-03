using UnityEngine;

public class TLCWComportamiento : EnemigoBase 
{
    [Header("Mecánica de Jefe Final (TLCW)")]
    [Tooltip("Porcentaje de vida (0.1 a 1.0) en el que TLCW desata todo su poder.")]
    public float umbralSegundaFase = 0.4f; 
    
    private bool enSegundaFase = false;
    private SistemaSalud miSalud;
    
    private float velocidadOriginal;
    private float cooldownOriginal;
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
        // 1. CHECADOR DE SEGUNDA FASE
        if (miSalud != null && !enSegundaFase)
        {
            if (miSalud.vidaActual <= miSalud.vidaMaxima * umbralSegundaFase)
            {
                EntrarEnSegundaFase();
            }
        }

        // 2. FASE DE DESCANSO
        if (temporizadorAtaque > 0)
        {
            Frenar(); 
            return; 
        }

        if (temporizadorDecision > 0) temporizadorDecision -= Time.deltaTime;

        // 3. TOMA DE DECISIONES IMPLACABLE
        if (distanciaActual <= distanciaAtaque)
        {
            Frenar(); 
            anim.SetTrigger("AtaqueRapido");
            temporizadorAtaque = cooldownAtaque;
            temporizadorDecision = 0f; 
        }
        else 
        {
            if (temporizadorDecision <= 0)
            {
                // Un jefe final dispara mucho más seguido que los demás
                int probabilidadDisparo = enSegundaFase ? 65 : 35; 
                int dado = Random.Range(0, 100);

                if (dado < probabilidadDisparo)
                {
                    Frenar(); 
                    anim.SetTrigger("AtaqueDistancia");
                    temporizadorAtaque = cooldownAtaque;
                }
                else
                {
                    // En su segunda fase, toma decisiones el doble de rápido (0.5s en vez de 1s)
                    temporizadorDecision = enSegundaFase ? 0.5f : 1.0f; 
                }
            }
            else
            {
                Mover(); 
            }
        }
    }

    private void EntrarEnSegundaFase()
    {
        enSegundaFase = true;
        // TLCW rompe sus límites de velocidad y tiempos de espera
        velocidad = velocidadOriginal * 1.8f; 
        cooldownAtaque = cooldownOriginal * 0.4f; 
        Debug.Log("¡TLCW ha entrado en Segunda Fase! Es imparable.");
    }
}