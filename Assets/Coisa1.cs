using UnityEngine;

public class Coisa1 : MonoBehaviour
{
    public float forcaSalto = 6f;
    public float forcaChuto = 12f;

    private Rigidbody rb;
    private bool saltou = false;
    private bool levouChuto = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError(
                "Rigidbody não encontrado no objeto: " +
                gameObject.name
            );
        }
        else
        {
            Debug.Log(
                "Rigidbody encontrado em: " +
                rb.gameObject.name
            );
        }
    }

    void Update()
    {
        if (rb == null)
            return;

        // Aplica o chuto quando a bola começa a subir
        if (saltou && !levouChuto &&
            rb.linearVelocity.y > 0.1f)
        {
            Vector3 direcaoChuto =
                new Vector3(0.5f, 0.8f, 1f).normalized;

            rb.AddForce(
                direcaoChuto * forcaChuto,
                ForceMode.Impulse
            );

            levouChuto = true;

            Debug.Log("A bola levou um chuto invisível!");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log(
            "A bola colidiu com: " +
            collision.gameObject.name
        );

        // Salta apenas na primeira colisão
        if (!saltou && rb != null)
        {
            saltou = true;

            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                forcaSalto,
                rb.linearVelocity.z
            );

            Debug.Log("A bola saltou!");
        }
    }
}