using UnityEngine;

public class SistemaSalud : MonoBehaviour
{
    [Header("Estadisticas")]
    public float vidaMaxima = 100f;
    public float vidaActual;

    [Header("Cooldown de Daño")]
    public float tiempoInvulnerabilidad = 0.5f; // Medio segundo intocable tras recibir un golpe
    private float temporizadorInvulnerable = 0f;

    private Animator anim;

    void Start()
    {
        vidaActual = vidaMaxima;
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // El reloj del cooldown bajando
        if (temporizadorInvulnerable > 0)
        {
            temporizadorInvulnerable -= Time.deltaTime;
        }
    }

    public void RecibirDano(float cantidad)
    {
        if (temporizadorInvulnerable > 0) return;

        // --- LA MAGIA DEL PARRY ---
        // Si tu animación actual se llama "Parry-Player", no recibes daño
        if (anim != null && anim.GetCurrentAnimatorStateInfo(0).IsName("Parry-Player"))
        {
            Debug.Log("¡PARRY EXITOSO! Bloqueaste el ataque.");
            return; // El return cancela el código y evita que te bajen la vida
        }
        // --------------------------

        vidaActual -= cantidad;
        temporizadorInvulnerable = tiempoInvulnerabilidad; 

        Debug.Log(gameObject.name + " recibio " + cantidad + " de dano. Vida restante: " + vidaActual);
        
        if(anim != null) anim.SetTrigger("RecibirDano");

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        Debug.Log(gameObject.name + " ha sido derrotado.");
        gameObject.SetActive(false);
    }
}