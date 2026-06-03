using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class JugadorController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 4f;
    private Rigidbody2D rb;
    private Animator anim;

    [Header("Configuración de Parry")]
    public bool bonusParryActivo = false;
    public float tiempoMaximoBonus = 3f; // El jugador tiene 3 segundos para contraatacar
    private float temporizadorBonusParry = 0f;

    [Header("Combate Cuerpo a Cuerpo")]
    public Transform puntoDeAtaque; 
    public float radioAtaque = 0.5f;
    public LayerMask capaEnemigo; 
    public float danoAtaqueRapido = 10f;

    [Header("Combate a Distancia")]
    public GameObject prefabProyectil; // La bala que disparará el jugador
    public Transform puntoDisparo;     // De dónde sale la bala

    [Header("Tiempos de Recarga")]
    public float tiempoEntreAtaques = 0.5f;
    private float temporizadorAtaque;
    
    private bool estaAtacando = false; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 
        rb.freezeRotation = true; 
    }

    void Update()
    {
        // Si estamos recibiendo daño, nos congelamos
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("Daño-Player"))
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return; 
        }

        // Si mi vida llegó a 0, ignoro el teclado y me quedo quieto
        if (GetComponent<SistemaSalud>().vidaActual <= 0) return;

        // --- RELOJ DEL BONUS PARRY ---
        if (bonusParryActivo)
        {
            // Le restamos tiempo al reloj según los cuadros por segundo
            temporizadorBonusParry -= Time.deltaTime; 
            
            // Si el tiempo se acaba, quitamos el bonus
            if (temporizadorBonusParry <= 0)
            {
                bonusParryActivo = false;
                Debug.Log("Se enfrió el arma. Perdiste el bonus del Parry.");
            }
        }
        // -----------------------------

        if (temporizadorAtaque > 0)
        {
            temporizadorAtaque -= Time.deltaTime;
        }
        else
        {
            estaAtacando = false; 
        }

        if (estaAtacando) return; 

        ManejarMovimiento();
        ManejarCombate();
    }

    public void ActivarBonusParry()
    {
        bonusParryActivo = true;
        temporizadorBonusParry = tiempoMaximoBonus; // Arrancamos la cuenta regresiva de 3 segundos
        Debug.Log("¡Arma cargada! Tienes " + tiempoMaximoBonus + " segundos para hacer el contraataque.");
    }
    
    void ManejarMovimiento()
    {
        float movimiento = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed) movimiento = -1f;
            else if (Keyboard.current.dKey.isPressed) movimiento = 1f;
        }

        rb.linearVelocity = new Vector2(movimiento * velocidad, rb.linearVelocity.y);

        if (movimiento != 0) anim.SetBool("isWalking", true);
        else anim.SetBool("isWalking", false);

        if (movimiento > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (movimiento < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    void ManejarCombate()
    {
        if (Keyboard.current == null) return;

        // ATAQUE CERCANO (Tecla H)
        if (Keyboard.current.hKey.wasPressedThisFrame && temporizadorAtaque <= 0)
        {
            EjecutarAccion("AtaqueRapido"); 
        }
        // ATAQUE A DISTANCIA (Tecla J)
        else if (Keyboard.current.jKey.wasPressedThisFrame && temporizadorAtaque <= 0)
        {
            EjecutarAccion("AtaqueDistancia"); 
        }
        // PARRY (Tecla Espacio)
        else if (Keyboard.current.spaceKey.wasPressedThisFrame && temporizadorAtaque <= 0)
        {
            EjecutarAccion("Parry"); 
        }
    }

    void EjecutarAccion(string nombreTrigger)
    {
        estaAtacando = true; 
        temporizadorAtaque = tiempoEntreAtaques; 
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
        anim.SetTrigger(nombreTrigger); 
    }

    public void GolpearFisicamente()
    {
        if (puntoDeAtaque == null) return;
        Collider2D[] enemigosGolpeados = Physics2D.OverlapCircleAll(puntoDeAtaque.position, radioAtaque, capaEnemigo);
        
        float danoFinal = bonusParryActivo ? danoAtaqueRapido * 2f : danoAtaqueRapido;
        bool golpeAcertado = false; // Nueva variable para saber si le dimos a algo

        foreach (Collider2D enemigo in enemigosGolpeados)
        {
            SistemaSalud salud = enemigo.GetComponent<SistemaSalud>();
            if (salud != null) 
            {
                salud.RecibirDano(danoFinal);
                golpeAcertado = true; // Confirmamos que le pegamos al gato
            }
        }
        
        // Solo te quitamos el bonus de daño si de verdad acertaste el golpe
        if (golpeAcertado)
        {
            bonusParryActivo = false; 
        }
    }

    void InstanciarProyectil()
    {
        if (prefabProyectil != null && puntoDisparo != null)
        {
            GameObject bala = Instantiate(prefabProyectil, puntoDisparo.position, puntoDisparo.rotation);
            bala.transform.localScale = transform.localScale; 
        }
    }

    void OnDrawGizmosSelected()
    {
        if (puntoDeAtaque == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(puntoDeAtaque.position, radioAtaque);
    }

        // La animación llamará a esta función en el fotograma exacto del disparo
    public void AnimEvent_DispararJugador()
    {
        InstanciarProyectil();
    }
}