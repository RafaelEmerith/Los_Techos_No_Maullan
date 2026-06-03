using UnityEngine;

public class LimitesEscenario : MonoBehaviour
{
    void Start()
    {
        // Obtenemos la cámara principal
        Camera cam = Camera.main;
        if (cam == null) return;

        // Calculamos el tamaño real de la pantalla en unidades de Unity
        float altoPantalla = 2f * cam.orthographicSize;
        float anchoPantalla = altoPantalla * cam.aspect;

        // --- CREAR MURO IZQUIERDO ---
        // Generamos un objeto vacío mediante código
        GameObject muroIzq = new GameObject("MuroIzquierdo_Auto");
        // Le agregamos su física
        BoxCollider2D colIzq = muroIzq.AddComponent<BoxCollider2D>();
        // Le damos forma de pared alta
        colIzq.size = new Vector2(1f, altoPantalla + 5f); 
        // Lo posicionamos exactamente en el borde izquierdo de la cámara
        muroIzq.transform.position = new Vector3(cam.transform.position.x - (anchoPantalla / 2f) - 0.5f, cam.transform.position.y, 0);

        // --- CREAR MURO DERECHO ---
        GameObject muroDer = new GameObject("MuroDerecho_Auto");
        BoxCollider2D colDer = muroDer.AddComponent<BoxCollider2D>();
        colDer.size = new Vector2(1f, altoPantalla + 5f);
        muroDer.transform.position = new Vector3(cam.transform.position.x + (anchoPantalla / 2f) + 0.5f, cam.transform.position.y, 0);
    }
}