using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemigoBase : MonoBehaviour
{
    [Header("Estadísticas Base")]
    public float velocidad = 2.0f;
    public float distanciaAtaque = 1.8f;
    public float cooldownAtaque = 2.0f;

    [Header("Combate")]
    public float danoMelee = 10f;
    [Tooltip("Puedes usar el mismo punto para disparo y ataque cuerpo a cuerpo.")]
    public Transform puntoDeAtaque; 
    public float radioAtaque = 0.5f;
    public LayerMask capaJugador;

    [Header("Combate a Distancia")]
    public GameObject prefabProyectil;
    public Transform puntoDisparo;

    protected Transform player;
    protected Rigidbody2D rb;
    protected Animator anim;
    protected float temporizadorAtaque;
    protected float distanciaActual;

    protected virtual void Start()
    {
        GameObject p = GameObject.Find("Player");
        if (p != null) player = p.transform;

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.freezeRotation = true;
        temporizadorAtaque = cooldownAtaque;

        // --- CORRECCIÓN AUTOMÁTICA DE LOS PUNTOS ---
        // Obliga a que los puntos siempre estén en la parte delantera del enemigo (X positivo),
        // sin importar dónde los hayas dejado tirados en el editor de Unity.
        
        if (puntoDeAtaque != null)
        {
            puntoDeAtaque.localPosition = new Vector3(Mathf.Abs(puntoDeAtaque.localPosition.x), puntoDeAtaque.localPosition.y, puntoDeAtaque.localPosition.z);
        }
        
        if (puntoDisparo != null)
        {
            puntoDisparo.localPosition = new Vector3(Mathf.Abs(puntoDisparo.localPosition.x), puntoDisparo.localPosition.y, puntoDisparo.localPosition.z);
        }
    }

    protected virtual void Update()
    {
        if (player == null) return;

        SistemaSalud miSalud = GetComponent<SistemaSalud>();
        if (miSalud == null || miSalud.vidaActual <= 0) return;

        SistemaSalud saludJugador = player.GetComponent<SistemaSalud>();
        if (saludJugador != null && saludJugador.vidaActual <= 0)
        {
            Frenar();
            return;
        }

        AnimatorStateInfo estadoActual = anim.GetCurrentAnimatorStateInfo(0);
        if (estadoActual.IsTag("Accion") || estadoActual.IsName("Daño-Hecker") || estadoActual.IsName("Daño-Bingus") || estadoActual.IsName("Daño-Sogga") || estadoActual.IsName("Daño-TLCW") || estadoActual.IsName("Daño-Floppa")) 
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return; 
        }

        distanciaActual = Vector2.Distance(transform.position, player.position);
        MirarAlJugador();

        if (temporizadorAtaque > 0)
        {
            temporizadorAtaque -= Time.deltaTime;
        }

        ComportamientoIA();
    }

    protected void InstanciarProyectil()
    {
        if (prefabProyectil == null || puntoDisparo == null) return;
        
        GameObject bala = Instantiate(prefabProyectil, puntoDisparo.position, puntoDisparo.rotation);
        bala.transform.localScale = transform.localScale;
    }

    protected virtual void ComportamientoIA()
    {
        // La clase base no hace nada aquí. Hecker y los demás llenarán este espacio.
    }

    protected void Mover()
    {
        Vector2 direccion = new Vector2(player.position.x - transform.position.x, 0).normalized;
        rb.linearVelocity = new Vector2(direccion.x * velocidad, rb.linearVelocity.y);
        anim.SetBool("isWalking", true);
    }

    protected void Frenar()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        anim.SetBool("isWalking", false);
    }

    protected virtual void MirarAlJugador()
    {
        // MATEMÁTICA AUTOMÁTICA: Adiós a las casillas manuales.
        // Usa el valor absoluto para garantizar que la escala no se invierta accidentalmente.
        float escalaX = Mathf.Abs(transform.localScale.x);
        
        if (player.position.x > transform.position.x)
        {
            transform.localScale = new Vector3(escalaX, transform.localScale.y, transform.localScale.z);
        }
        else
        {
            transform.localScale = new Vector3(-escalaX, transform.localScale.y, transform.localScale.z);
        }
    }

    protected void EjecutarGolpeFisico(float dano)
    {
        if (puntoDeAtaque == null) return;
        Collider2D[] objetosGolpeados = Physics2D.OverlapCircleAll(puntoDeAtaque.position, radioAtaque, capaJugador);
        
        foreach (Collider2D objeto in objetosGolpeados)
        {
            Animator playerAnim = objeto.GetComponent<Animator>();
            
            if (playerAnim != null && playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Parry-Player"))
            {
                JugadorController jugador = objeto.GetComponentInParent<JugadorController>();
                if (jugador != null) jugador.ActivarBonusParry();

                temporizadorAtaque = cooldownAtaque + 3f;
                if (anim != null) anim.SetTrigger("RecibirDano"); 
                Frenar();
                return; 
            }

            SistemaSalud salud = objeto.GetComponent<SistemaSalud>();
            if (salud != null) salud.RecibirDano(dano);
        }
    }

    public void AnimEvent_Disparar()
    {
        InstanciarProyectil();
    }

    public void AnimEvent_Golpear()
    {
        EjecutarGolpeFisico(danoMelee); 
    }

    void OnDrawGizmosSelected()
    {
        if (puntoDeAtaque == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(puntoDeAtaque.position, radioAtaque);
    }
}