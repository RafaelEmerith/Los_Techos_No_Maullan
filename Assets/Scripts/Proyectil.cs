using UnityEngine;

public class Proyectil : MonoBehaviour
{
    [Header("Ajustes de la Bala")]
    public float velocidad = 5f;
    public float dano = 10f;
    public float tiempoDeVida = 4f;

    [Header("Configuración Visual")]
    [Tooltip("Activa esto si el dibujo de la bala apunta a la izquierda por defecto.")]
    public bool dibujadaHaciaIzquierda = false;

    [Header("Configuración de Combate")]
    [Tooltip("Escribe 'Player' si la dispara un enemigo, o 'Enemigo' si la disparas tú.")]
    public string tagObjetivo = "Player"; // <-- ¡NUEVA VARIABLE PARA REUTILIZAR EL SCRIPT!

    void Start()
    {
        // Autodestrucción por si falla el tiro y sale de la pantalla
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        // Define hacia dónde es "Adelante" para este dibujo
        Vector2 direccionNatural = dibujadaHaciaIzquierda ? Vector2.left : Vector2.right;
        
        // Si quien disparó está volteado (escala negativa), invertimos el vuelo
        float multiplicadorEscala = transform.localScale.x > 0 ? 1f : -1f;

        transform.Translate(direccionNatural * multiplicadorEscala * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D choque)
    {
        // EL CHIVATO: Nos dirá en la consola todo lo que toca la bala
        Debug.Log("La bala tocó a: " + choque.gameObject.name + " | Su Tag es: " + choque.tag);
        // 1. CHOQUE DE PODERES: Si esta bala choca contra OTRA bala, se anulan mutuamente
        if (choque.GetComponent<Proyectil>() != null)
        {
            Destroy(choque.gameObject); // Destruye la otra bala
            Destroy(gameObject);        // Se destruye a sí misma
            return; // Corta el código aquí para que no busque hacer daño
        }

        // 2. LÓGICA NORMAL: Si choca contra su objetivo (Player o Enemigo)
        if (choque.CompareTag(tagObjetivo))
        {
            SistemaSalud salud = choque.GetComponent<SistemaSalud>();
            if (salud != null)
            {
                salud.RecibirDano(dano);
            }
            Destroy(gameObject); 
        }
    }
}